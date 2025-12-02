using Core.Entities;

namespace Core.Contracts.Repositories
{
    public interface IEmployeeReadRepository
    {
        Task<Employee> GetAsync(int id);
        Task<Employee> GetAsync(string firstName, string lastName);
        Task<IEnumerable<Employee>> GetAllAsync();
    }
}