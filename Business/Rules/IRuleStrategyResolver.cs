using Entities.Enums;

namespace Business.Rules;

public interface IRuleStrategyResolver
{
    IRuleStrategy Resolve(RuleType ruleType);
}
