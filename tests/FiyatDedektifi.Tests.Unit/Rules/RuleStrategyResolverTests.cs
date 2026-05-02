using Business.Rules;
using Entities.Enums;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Unit.Rules;

public class RuleStrategyResolverTests
{
    private readonly RuleStrategyResolver _sut;

    public RuleStrategyResolverTests()
    {
        // DI'da olduğu gibi tüm strategy'leri inject ediyoruz
        var strategies = new IRuleStrategy[]
        {
            new TargetPriceRuleStrategy(),
            new PercentageDropRuleStrategy(),
            new EveryChangeRuleStrategy()
        };
        _sut = new RuleStrategyResolver(strategies);
    }

    [Theory]
    [InlineData(RuleType.TargetPrice, typeof(TargetPriceRuleStrategy))]
    [InlineData(RuleType.PercentageDrop, typeof(PercentageDropRuleStrategy))]
    [InlineData(RuleType.EveryChange, typeof(EveryChangeRuleStrategy))]
    public void Resolve_returns_correct_strategy_for_each_rule_type(RuleType ruleType, Type expected)
    {
        var strategy = _sut.Resolve(ruleType);

        strategy.Should().NotBeNull();
        strategy.Should().BeOfType(expected);
        strategy.RuleType.Should().Be(ruleType);
    }

    [Fact]
    public void Resolve_throws_NotSupportedException_for_unknown_rule_type()
    {
        // Enum dışı bir değer cast'leyerek geçersiz tipi simüle ediyoruz
        var unknownType = (RuleType)999;

        var act = () => _sut.Resolve(unknownType);

        act.Should().Throw<NotSupportedException>()
            .WithMessage("*999*");
    }

    [Fact]
    public void Resolve_throws_when_no_strategies_registered()
    {
        var emptyResolver = new RuleStrategyResolver(Array.Empty<IRuleStrategy>());

        var act = () => emptyResolver.Resolve(RuleType.TargetPrice);

        act.Should().Throw<NotSupportedException>();
    }
}
