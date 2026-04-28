using Entities.Enums;

namespace Business.Rules;

public class RuleStrategyResolver : IRuleStrategyResolver
{
    private readonly IEnumerable<IRuleStrategy> _strategies;

    public RuleStrategyResolver(IEnumerable<IRuleStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IRuleStrategy Resolve(RuleType ruleType)
    {
        var strategy = _strategies.FirstOrDefault(s => s.RuleType == ruleType);
        
        if (strategy == null)
        {
            throw new NotSupportedException($"Rule type {ruleType} is not supported.");
        }

        return strategy;
    }
}
