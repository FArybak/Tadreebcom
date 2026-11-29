using Application.Features.Auth;
using Application.Interfaces;
using Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IStudentService, StudentService>();

            services.AddScoped<ICompanyService, CompanyService>();

            services.AddScoped<IInternshipService, InternshipService>();
            services.AddScoped<IInternshipApplicationService, InternshipApplicationService>();
            services.AddScoped<ISavedInternshipService, SavedInternshipService>();

            services.AddScoped<IAccountService, AccountService>();

            services.AddScoped<IAdminCompanyService, AdminCompanyService>();
            services.AddScoped<IAdminInternshipService, AdminInternshipService>();
            services.AddScoped<IAdminDashboardService, AdminDashboardService>();
            services.AddScoped<IAdminStudentService, AdminStudentService>();
            services.AddScoped<IAdminApplicationService, AdminApplicationService>();

            return services;

        }

    }
}