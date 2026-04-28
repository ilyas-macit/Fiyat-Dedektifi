using Entities.Enums;

namespace Business.Rules;

public class TargetPriceRuleStrategy : IRuleStrategy
{
    public RuleType RuleType => RuleType.TargetPrice;

    public bool IsMatch(decimal oldPrice, decimal newPrice, decimal ruleValue)
    {
        return newPrice <= ruleValue;
    }
}
