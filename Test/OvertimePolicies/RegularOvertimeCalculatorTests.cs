using OvertimePolicies.Services.Calculators;
using Xunit;

namespace Test.OvertimePolicies
{
    public class RegularOvertimeCalculatorTests
    {
        [Theory]
        [InlineData(14500000, 5.5, 507500)] //[baseSalary, overtimeHours, expectedResult]
        public void RegularCalculator_Calculate(decimal baseSalary, decimal overtimeHours, decimal expected)
        {
            var calculator = new RegularOvertimeCalculator();
            decimal calculatedOvertime = calculator.CalculateOvertime(baseSalary, overtimeHours);
            Assert.Equal(expected, calculatedOvertime);
        }
    }
}