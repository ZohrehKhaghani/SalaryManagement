using Microsoft.Extensions.DependencyInjection;
using OvertimePolicies.Contracts;
using OvertimePolicies.Services.Calculators;
using OvertimePolicies.Services.Factories;

namespace OvertimePolicies
{
    public static class OvertimePoliciesServiceRegistration
    {
        public static IServiceCollection AddOvertimePolicies(this IServiceCollection services)
        {
            services.AddScoped <IOvertimeCalculator, RegularOvertimeCalculator>();
            services.AddScoped<IOvertimeCalculator, HolidayOvertimeCalculator>();
            services.AddScoped<IOvertimeCalculator, NightShiftOvertimeCalculator>();

            services.AddScoped<IOvertimeCalculatorFactory, OvertimeCalculatorFactory>();

            return services;
        }
    }
}
