using OvertimePolicies.Shared;

namespace OvertimePolicies.Contracts
{
    public interface IOvertimeCalculatorFactory
    {
        IOvertimeCalculator GetCalculator(OvertimeType type);
    }
}
