using Core.Contracts.Repositories;
using Core.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class CompensationWriteRepository : ICompensationWriteRepository
    {
        private readonly AppDbContext _dbContext;
        public CompensationWriteRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Compensation> AddAsync(Compensation compensation)
        {
            await _dbContext.Compensations.AddAsync(compensation);
            int result = await _dbContext.SaveChangesAsync();
            if (result == 0)
                throw new InvalidOperationException("Compensation could not be saved.");

            return compensation;
        }
        public async Task<Compensation> UpdateAsync(Compensation compensation)
        {
            Compensation existingCompensation = await _dbContext.Compensations.FindAsync(compensation.Id);
            if (existingCompensation == null)
                throw new Exception("Not found.");

            //_dbContext.Entry(existingCompensation).CurrentValues.SetValues(compensation);
            existingCompensation.BasePay = compensation.BasePay;
            existingCompensation.SignOnBonus = compensation.SignOnBonus;
            existingCompensation.TransportationAllowance = compensation.TransportationAllowance;
            existingCompensation.OvertimeHours = compensation.OvertimeHours;
            existingCompensation.Date = compensation.Date;
            existingCompensation.CalculatedSalary = compensation.CalculatedSalary;

            int result = await _dbContext.SaveChangesAsync();

            if (result == 0)
                throw new InvalidOperationException("Compensation could not be saved.");

            return existingCompensation;
        }
        public async Task<int> DeleteAsync(int compensationId)
        {
            Compensation entity = await _dbContext.Compensations.FindAsync(compensationId);
            if (entity == null)
                return 0;

            _dbContext.Compensations.Remove(entity);
            return await _dbContext.SaveChangesAsync();
        }
    }
}
