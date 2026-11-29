using Application.Common.Settings;
using Application.Interfaces;
using Infrastructure.Authentication;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Interceptors;
using Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{

    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure( //Insted of adding the ApplicationDbContext and other services to the program.cs file by had and each at a time, we can use this method to add all the services at once by calling this method in the program.cs file and keep it clean.
            this IServiceCollection services, IConfiguration configuration) //This method uses (IConfiguration configuration) which reads the appsettings.json file and gets the connection string from it.
                                                                            //This method also uses (IServiceCollection services) which is used to inject the ApplicationDbContext and other services into the program.cs file so that they can be used in the controllers and services.
                                                                            //We use the "this" keyword before the IServiceCollection so what when we call this method we can call it like this: builder.services.AddInfrastructure(configuration) instead of DependencyInjection.AddInfrastructure(services, configuration) like a built-in feature.
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."); //This code looks for the connection string in the appsettings.json file and if it is not found it throws an exception with this message.

            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<AuditableEntitySaveChangesInterceptor>();

            services.AddDbContext<ApplicationDbContext>((provider, options) => //This code injects the ApplicationDbContext into my program.cs file so that I can use it in my controllers and services.
                options
                    .UseSqlServer(connectionString) //Using the SSMS, SQL Server Management Studio.
                    .UseSnakeCaseNamingConvention() //This code converts the C# class names from PascalCase to snake_case when creating the SQL tables so that I don't have to manually specify the column names like this (.HasColumnName("student_id")).
                    .AddInterceptors(provider.GetRequiredService<AuditableEntitySaveChangesInterceptor>()));

            services.AddScoped<IApplicationDbContext>(provider =>
                provider.GetRequiredService<ApplicationDbContext>());

            services.AddOptions<JwtSettings>()
                .BindConfiguration(JwtSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<AdminSettings>()
                .BindConfiguration(AdminSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
            services.AddSingleton<IJwtTokenService, JwtTokenService>();

            services.AddScoped<DemoDataSeeder>();

            return services;
        }
    }
}