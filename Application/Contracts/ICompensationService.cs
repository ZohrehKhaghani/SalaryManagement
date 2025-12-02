using Core.Entities;
using OvertimePolicies.Shared;

namespace Application.Contracts
{
    public interface ICompensationService
    {
        Task<Compensation> GetAsync(int employeeId, DateTime date);
        Task<List<Compensation>> GetRangeAsync(int employeeId, DateTime startDate, DateTime endDate);
        Task<Compensation> AddAsync(Compensation compensation, OvertimeType overtimeType);
        Task<Compensation> UpdateAsync(Compensation compensation, OvertimeType overtimeType);
        Task<int> DeleteAsync(int id);
    }
}