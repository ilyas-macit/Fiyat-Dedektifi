using Entities.Enums;

namespace Business.Rules;

public class PercentageDropRuleStrategy : IRuleStrategy
{
    public RuleType RuleType => RuleType.PercentageDrop;

    public bool IsMatch(decimal oldPrice, decimal newPrice, decimal ruleValue)
    {
        if (oldPrice <= 0) return false;
        
        var dropPercentage = ((oldPrice - newPrice) / oldPrice) * 100;
        return dropPercentage >= ruleValue;
    }
}
