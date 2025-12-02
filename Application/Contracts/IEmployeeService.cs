using Core.Entities;

namespace Application.Contracts
{
    public interface IEmployeeService
    {
        Task<Employee> GetAsync(int employeeId);
        Task<Employee> GetAsync(string firstName, string lastName);
        Task<List<Employee>> GetAllAsync();
    }
}
