using OvertimePolicies.Contracts;
using OvertimePolicies.Shared;

namespace OvertimePolicies.Services.Factories
{
    public class OvertimeCalculatorFactory : IOvertimeCalculatorFactory
    {
        private readonly Dictionary<OvertimeType, IOvertimeCalculator> _calculators;
        public OvertimeCalculatorFactory(IEnumerable<IOvertimeCalculator> calculators)
        {
            _calculators = calculators.ToDictionary(c => c.Type, c => c);
        }

        public IOvertimeCalculator GetCalculator(OvertimeType type)
        {
            if (_calculators.TryGetValue(type, out var calculator))
                return calculator;

            throw new ArgumentException($"No calculator for type '{type}' was found.");
        }
    }
}