using Application.Contracts;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICompensationService, CompensationService>();
            services.AddScoped<IEmployeeService, EmployeeService>();

            return services;
        }
    }
}
