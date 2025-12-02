using OvertimePolicies.Shared;

namespace OvertimePolicies.Contracts
{
    public interface IOvertimeCalculator
    {
        OvertimeType Type { get; }
        decimal CalculateOvertime(decimal baseSalary, decimal overtimeHours);
    }
}