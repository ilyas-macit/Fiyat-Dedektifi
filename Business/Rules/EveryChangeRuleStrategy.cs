using Entities.Enums;

namespace Business.Rules;

public class EveryChangeRuleStrategy : IRuleStrategy
{
    public RuleType RuleType => RuleType.EveryChange;

    public bool IsMatch(decimal oldPrice, decimal newPrice, decimal ruleValue)
    {
        // Rule: Difference must be at least 1 TL
        return Math.Abs(oldPrice - newPrice) >= 1m;
    }
}
