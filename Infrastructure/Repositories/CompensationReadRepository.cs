using System.Data;
using Dapper;
using Core.Contracts.Repositories;
using Core.Entities;

namespace Infrastructure.Repositories
{
    public class CompensationReadRepository : ICompensationReadRepository
    {
        private readonly IDbConnection _dbConnection;
        public CompensationReadRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<Compensation> GetAsync(int employeeId, DateTime date)
        {
            string getQuery = @"SELECT  [Id]
                                        ,[EmployeeId]
                                        ,[BasePay]
                                        ,[SignOnBonus]
                                        ,[TransportationAllowance]
                                        ,[Date]
                                        ,[CalculatedSalary]
                                FROM [Compensation] 
                                WHERE [EmployeeId] = @EmployeeId AND CAST([Date] AS DATE) = CAST(@Date AS DATE)";

            Compensation compensation = await _dbConnection.QuerySingleOrDefaultAsync<Compensation>(
                getQuery, 
                new { EmployeeId = employeeId, Date = date}
                );
            return compensation;
        }
        public async Task<IEnumerable<Compensation>> GetRangeAsync(int employeeId, DateTime startDate, DateTime endDate)
        {
            string getQuery = @"SELECT  [Id]
                                        ,[EmployeeId]
                                        ,[BasePay]
                                        ,[SignOnBonus]
                                        ,[TransportationAllowance]
                                        ,[Date]
                                        ,[CalculatedSalary]
                                FROM [Compensation] 
                                WHERE [EmployeeId] = @EmployeeId AND CAST([Date] AS DATE) BETWEEN CAST(@StartDate AS DATE) AND CAST(@EndDate AS DATE)";
            IEnumerable<Compensation> compensations = await _dbConnection.QueryAsync<Compensation>(
                getQuery, 
                new { EmployeeId = employeeId, StartDate = startDate, EndDate = endDate}
            );
            return compensations;
        }
    }
}