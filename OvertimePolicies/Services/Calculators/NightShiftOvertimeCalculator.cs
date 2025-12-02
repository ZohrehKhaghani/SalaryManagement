using OvertimePolicies.Contracts;
using OvertimePolicies.Shared;

namespace OvertimePolicies.Services.Calculators
{
    public class NightShiftOvertimeCalculator : IOvertimeCalculator
    {
        public OvertimeType Type => OvertimeType.NightShift;
        public decimal CalculateOvertime(decimal baseSalary, decimal overtimeHours)
        {
            decimal overtimePayPerHour = baseSalary / 220 * 0.35m;
            decimal overtimePay = decimal.Round(overtimePayPerHour * overtimeHours, 2);
            return overtimePay;
        }
    }
}