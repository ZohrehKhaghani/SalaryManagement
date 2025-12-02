using Core.Contracts.Repositories;
using Core.Entities;
using Dapper;
using System.Data;

namespace Infrastructure.Repositories
{
    public class EmployeeReadRepository : IEmployeeReadRepository
    {
        protected readonly IDbConnection _dbConnection;
        public EmployeeReadRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<Employee> GetAsync(int id)
        {
            string getQuery = @"SELECT  [Id]
                                        ,[FirstName]
                                        ,[LastName]
                                FROM [Employee] 
                                WHERE [Id] = @Id";

            Employee employee = await _dbConnection.QuerySingleOrDefaultAsync<Employee>(
                getQuery,
                new { Id = id }
                );
            return employee;
        }
        public async Task<Employee> GetAsync(string firstName, string lastName)
        {
            string getQuery = @"SELECT  [Id]
                                        ,[FirstName]
                                        ,[LastName]
                                FROM [Employee] 
                                WHERE LOWER([FirstName]) = LOWER(@FirstName) AND LOWER([LastName]) = LOWER(@LastName)";

            Employee employee = await _dbConnection.QuerySingleOrDefaultAsync<Employee>(
                getQuery,
                new { FirstName = firstName, LastName = lastName }
                );
            return employee;
        }
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            string getQuery = @"SELECT  [Id]
                                        ,[FirstName]
                                        ,[LastName]
                                FROM [Employee]";
            IEnumerable<Employee> employees = await _dbConnection.QueryAsync<Employee>(getQuery);
            return employees;
        }
    }
}