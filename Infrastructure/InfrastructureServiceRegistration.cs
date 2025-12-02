using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Core.Contracts.Repositories;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<IDbConnection>(sp =>
            {
                return new SqlConnection(connectionString);
            });

            services.AddScoped<IEmployeeReadRepository, EmployeeReadRepository>();
            services.AddScoped<ICompensationReadRepository, CompensationReadRepository>();
            services.AddScoped<ICompensationWriteRepository, CompensationWriteRepository>();

            return services;
        }
    }
}
