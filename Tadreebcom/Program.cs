using Application;
using Infrastructure;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Tadreebcom;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 1_048_576;   // 1 MB is plenty for JSON requests
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPresentation();

var app = builder.Build();

// Development only, and only when switched on: apply migrations and insert demo data into an empty database.
if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Seeding:DemoData"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<DemoDataSeeder>().SeedAsync();
}

// The order matters.
app.UseExceptionHandler();      // catches everything below, returns Problem Details
app.UseStatusCodePages();       // gives empty 401, 403 and 404 responses a Problem Details body

if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.UseHttpsRedirection();
app.UseCors(CorsPolicies.Frontend);
app.UseAuthentication();        // fills HttpContext.User, also on [AllowAnonymous] endpoints
app.UseRateLimiter();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();             // /openapi/v1.json
    app.MapScalarApiReference().AllowAnonymous();  // /scalar
}

app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();

app.Run();