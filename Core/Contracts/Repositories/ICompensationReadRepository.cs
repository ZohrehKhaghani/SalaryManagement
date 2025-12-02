using Core.Entities;

namespace Core.Contracts.Repositories
{
    public interface ICompensationReadRepository
    {
        Task<Compensation> GetAsync(int employeeId, DateTime date);

        Task<IEnumerable<Compensation>> GetRangeAsync(int employeeId, DateTime startDate, DateTime endDate);
    }
}