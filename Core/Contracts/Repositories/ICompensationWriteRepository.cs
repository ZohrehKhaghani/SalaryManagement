using Core.Entities;

namespace Core.Contracts.Repositories
{
    public interface ICompensationWriteRepository
    {
        Task<Compensation> AddAsync (Compensation compensation);
        Task<Compensation> UpdateAsync (Compensation compensation);
        Task<int> DeleteAsync (int id);
    }
}