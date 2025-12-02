using Application.Contracts;
using Core.Contracts.Repositories;
using Core.Entities;

namespace Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeReadRepository _employeeReadRepository;
        public EmployeeService(IEmployeeReadRepository employeeReadRepository)
        {
            _employeeReadRepository = employeeReadRepository;
        }

        public async Task<Employee> GetAsync(int employeeId)
        {
            Employee employee = await _employeeReadRepository.GetAsync(employeeId);
            return employee;
        }
        public async Task<Employee> GetAsync(string firstName, string lastName)
        {
            Employee employee = await _employeeReadRepository.GetAsync(firstName, lastName);
            return employee;
        }
        public async Task<List<Employee>> GetAllAsync()
        {
            IEnumerable<Employee> employees = await _employeeReadRepository.GetAllAsync();
            return employees?.ToList();
        }
    }
}