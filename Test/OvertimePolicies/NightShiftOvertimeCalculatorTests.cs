using OvertimePolicies.Services.Calculators;
using Xunit;

namespace Test.OvertimePolicies
{
    public class NightShiftOvertimeCalculatorTests
    {
        [Theory]
        [InlineData(14500000, 5.5, 126875)] //[baseSalary, overtimeHours, expectedResult]
        public void NightShiftCalculator_Calculate(decimal baseSalary, decimal overtimeHours, decimal expected)
        {
            var calculator = new NightShiftOvertimeCalculator();
            decimal calculatedOvertime = calculator.CalculateOvertime(baseSalary, overtimeHours);
            Assert.Equal(expected, calculatedOvertime);
        }
    }
}