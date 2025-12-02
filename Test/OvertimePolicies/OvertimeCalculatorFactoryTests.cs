using OvertimePolicies.Contracts;
using OvertimePolicies.Services.Calculators;
using OvertimePolicies.Services.Factories;
using OvertimePolicies.Shared;
using Xunit;

namespace Test.OvertimePolicies
{
    public class OvertimeCalculatorFactoryTests
    {
        [Fact]
        public void Factory_ReturnsCorrectCalculator_IsRegularType()
        {
            var calculators = new IOvertimeCalculator[]
            {
                new RegularOvertimeCalculator(),
                new HolidayOvertimeCalculator(),
                new NightShiftOvertimeCalculator()
            };


            var calculatorFactory = new OvertimeCalculatorFactory(calculators);
            IOvertimeCalculator calculator = calculatorFactory.GetCalculator(OvertimeType.Regular);
            Assert.IsType<RegularOvertimeCalculator>(calculator);
        }
        [Fact]
        public void Factory_ReturnsCorrectCalculator_IsHolidayType()
        {
            var calculators = new IOvertimeCalculator[]
            {
                new RegularOvertimeCalculator(),
                new HolidayOvertimeCalculator(),
                new NightShiftOvertimeCalculator()
            };


            var calculatorFactory = new OvertimeCalculatorFactory(calculators);
            IOvertimeCalculator calculator = calculatorFactory.GetCalculator(OvertimeType.Holiday);
            Assert.IsType<HolidayOvertimeCalculator>(calculator);
        }
        [Fact]
        public void Factory_ReturnsCorrectCalculator_IsNightShiftType()
        {
            var calculators = new IOvertimeCalculator[]
            {
                new RegularOvertimeCalculator(),
                new HolidayOvertimeCalculator(),
                new NightShiftOvertimeCalculator()
            };


            var calculatorFactory = new OvertimeCalculatorFactory(calculators);
            IOvertimeCalculator calculator = calculatorFactory.GetCalculator(OvertimeType.NightShift);
            Assert.IsType<NightShiftOvertimeCalculator>(calculator);
        }
    }
}