using Application.Interfaces;
using Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Tadreebcom.Errors;
using Tadreebcom.OpenApi;
using Tadreebcom.Options;
using Tadreebcom.Services;

namespace Tadreebcom
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, CurrentUser>();

            services.AddControllers()
                .AddJsonOptions(options =>
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter(allowIntegerValues: false)));

            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();

            services.AddJwtAuthentication();
            services.AddApiRateLimiting();
            services.AddFrontendCors();

            services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
            services.AddHealthChecks().AddDbContextCheck<Infrastructure.Persistence.ApplicationDbContext>();

            return services;
        }

        private static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

            // Configured through options, so the key comes from the same validated JwtSettings
            // that JwtTokenService uses to sign tokens.
            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtSettings>>((options, jwt) =>
                {
                    var settings = jwt.Value;

                    options.MapInboundClaims = false;   // keep "sub" as "sub"
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = settings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = settings.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                        RequireSignedTokens = true,
                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        NameClaimType = JwtRegisteredClaimNames.Sub,
                        RoleClaimType = ClaimTypes.Role   // what JwtTokenService writes
                    };
                });

            // Secure by default: an endpoint without [Authorize] or [AllowAnonymous] still requires a login.
            services.AddAuthorizationBuilder()
                .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

            return services;
        }

        private static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
        {
            services.AddOptions<RateLimitSettings>()
                .BindConfiguration(RateLimitSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddRateLimiter(_ => { });

            services.AddOptions<RateLimiterOptions>()
                .Configure<IOptions<RateLimitSettings>>((options, rateLimits) =>
                {
                    var settings = rateLimits.Value;

                    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                    options.OnRejected = WriteRejectionAsync;

                    // Safety net for everything: per logged-in user, or per IP for anonymous visitors.
                    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
                        RateLimitPartition.GetFixedWindowLimiter(UserOrIp(http), _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = settings.GlobalPermitsPerMinute,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));

                    // Login and register: slows down password guessing and mass sign-ups, per IP.
                    options.AddPolicy(RateLimitPolicies.Auth, http =>
                        RateLimitPartition.GetSlidingWindowLimiter(ClientIp(http), _ => new SlidingWindowRateLimiterOptions
                        {
                            PermitLimit = settings.AuthPermitsPerMinute,
                            Window = TimeSpan.FromMinutes(1),
                            SegmentsPerWindow = 4,
                            QueueLimit = 0
                        }));

                    // Change password and delete account: they verify a password, so they are guessable.
                    options.AddPolicy(RateLimitPolicies.Sensitive, http =>
                        RateLimitPartition.GetSlidingWindowLimiter(UserOrIp(http), _ => new SlidingWindowRateLimiterOptions
                        {
                            PermitLimit = settings.SensitivePermitsPer15Minutes,
                            Window = TimeSpan.FromMinutes(15),
                            SegmentsPerWindow = 3,
                            QueueLimit = 0
                        }));
                });

            return services;
        }

        private static IServiceCollection AddFrontendCors(this IServiceCollection services)
        {
            services.AddOptions<CorsSettings>()
                .BindConfiguration(CorsSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddCors();

            services.AddOptions<CorsOptions>()
                .Configure<IOptions<CorsSettings>>((options, cors) =>
                    options.AddPolicy(CorsPolicies.Frontend, policy => policy
                        .WithOrigins(cors.Value.AllowedOrigins)
                        .WithMethods("GET", "POST", "PUT", "DELETE")
                        .WithHeaders("Authorization", "Content-Type")
                        .WithExposedHeaders("Content-Disposition", "Retry-After")   // CSV file name and rate limiting
                        .SetPreflightMaxAge(TimeSpan.FromHours(1))));

            return services;
        }

        private static async ValueTask WriteRejectionAsync(OnRejectedContext context, CancellationToken ct)
        {
            var http = context.HttpContext;

            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                http.Response.Headers.RetryAfter =
                    ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);

            http.Response.StatusCode = StatusCodes.Status429TooManyRequests;

            await http.RequestServices.GetRequiredService<IProblemDetailsService>().TryWriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = http,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Too many requests",
                        Detail = "You are sending requests too quickly. Please wait a moment and try again."
                    }
                });
        }

        private static string ClientIp(HttpContext http) =>
            http.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Role and id together, because a student and a company can share the same numeric id.
        private static string UserOrIp(HttpContext http)
        {
            var id = http.User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var role = http.User.FindFirstValue(ClaimTypes.Role);

            return id is not null ? $"{role}:{id}" : $"ip:{ClientIp(http)}";
        }
    }
}