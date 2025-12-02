using OvertimePolicies.Contracts;
using OvertimePolicies.Shared;

namespace OvertimePolicies.Services.Calculators
{
    public class HolidayOvertimeCalculator : IOvertimeCalculator
    {
        public OvertimeType Type => OvertimeType.Holiday;
        public decimal CalculateOvertime(decimal baseSalary, decimal overtimeHours)
        {
            decimal overtimePayPerHour = baseSalary / 220 * 1.9m;
            decimal overtimePay = decimal.Round(overtimePayPerHour * overtimeHours, 2);
            return overtimePay;
        }
    }
}