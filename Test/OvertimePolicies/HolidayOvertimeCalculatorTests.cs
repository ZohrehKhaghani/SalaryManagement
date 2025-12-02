using OvertimePolicies.Services.Calculators;
using Xunit;

namespace Test.OvertimePolicies
{
    public class HolidayOvertimeCalculatorTests
    {
        [Theory]
        [InlineData(14500000, 5.5, 688750)] //[baseSalary, overtimeHours, expectedResult]
        public void HolidayCalculator_Calculate(decimal baseSalary, decimal overtimeHours, decimal expected)
        {
            var calculator = new HolidayOvertimeCalculator();
            decimal calculatedOvertime = calculator.CalculateOvertime(baseSalary, overtimeHours);
            Assert.Equal(expected, calculatedOvertime);
        }
    }
}