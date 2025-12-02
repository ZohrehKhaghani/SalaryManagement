using OvertimePolicies.Contracts;
using OvertimePolicies.Shared;

namespace OvertimePolicies.Services.Calculators
{
    public class RegularOvertimeCalculator : IOvertimeCalculator
    {
        public OvertimeType Type => OvertimeType.Regular;
        public decimal CalculateOvertime(decimal baseSalary, decimal overtimeHours)
        {
            decimal overtimePayPerHour = baseSalary / 220 * 1.4m;
            decimal overtimePay = decimal.Round(overtimePayPerHour * overtimeHours, 2);
            return overtimePay;
        }
    }
}