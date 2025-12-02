using Application.Contracts;
using Core.Contracts.Repositories;
using Core.Entities;
using OvertimePolicies.Contracts;
using OvertimePolicies.Shared;

namespace Application.Services
{
    public class CompensationService : ICompensationService
    {
        private readonly ICompensationReadRepository _compensationReadRepository;
        private readonly ICompensationWriteRepository _compensationWriteRepository;
        private readonly IOvertimeCalculatorFactory _overtimeCalculatorFactory;
        public CompensationService(
            ICompensationReadRepository compensationReadRepository, 
            ICompensationWriteRepository compensationWriteRepository,
            IOvertimeCalculatorFactory overtimeCalculatorFactory)
        {
            _compensationReadRepository = compensationReadRepository;
            _compensationWriteRepository = compensationWriteRepository;
            _overtimeCalculatorFactory = overtimeCalculatorFactory;
        }

        public async Task<Compensation> GetAsync(int employeeId, DateTime date)
        {
            Compensation compensation = await _compensationReadRepository.GetAsync(employeeId, date);
            return compensation;
        }
        public async Task<List<Compensation>> GetRangeAsync(int employeeId, DateTime startDate, DateTime endDate)
        {
            IEnumerable<Compensation> compensations = await _compensationReadRepository.GetRangeAsync(employeeId, startDate, endDate);
            return compensations?.ToList();
        }
        public async Task<Compensation> AddAsync(Compensation compensation, OvertimeType overtimeType)
        {
            IOvertimeCalculator overtimeCalculator = _overtimeCalculatorFactory.GetCalculator(overtimeType);
            decimal overTimePay = overtimeCalculator.CalculateOvertime(compensation.BasePay, compensation.OvertimeHours);
            compensation.CalculatedSalary = 
                compensation.BasePay + 
                compensation.SignOnBonus +
                compensation.TransportationAllowance + 
                overTimePay;

            Compensation result = await _compensationWriteRepository.AddAsync(compensation);
            return result;
        }
        public async Task<Compensation> UpdateAsync(Compensation compensation, OvertimeType overtimeType)
        {
            IOvertimeCalculator overtimeCalculator = _overtimeCalculatorFactory.GetCalculator(overtimeType);
            decimal overTimePay = overtimeCalculator.CalculateOvertime(compensation.BasePay, compensation.OvertimeHours);
            compensation.CalculatedSalary =
                compensation.BasePay +
                compensation.SignOnBonus +
                compensation.TransportationAllowance +
                overTimePay;

            Compensation result = await _compensationWriteRepository.UpdateAsync(compensation);
            return result;
        }
        public async Task<int> DeleteAsync(int id)
        {
            int result = await _compensationWriteRepository.DeleteAsync(id);
            return result;
        }
    }
}