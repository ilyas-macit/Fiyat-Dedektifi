using Entities.Enums;

namespace Business.Rules;

public interface IRuleStrategy
{
    RuleType RuleType { get; }
    bool IsMatch(decimal oldPrice, decimal newPrice, decimal ruleValue);
}
