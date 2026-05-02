using Business.Rules;
using Entities.Enums;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Unit.Rules;

public class EveryChangeRuleStrategyTests
{
    private readonly EveryChangeRuleStrategy _sut = new();

    [Fact]
    public void RuleType_should_be_EveryChange()
    {
        _sut.RuleType.Should().Be(RuleType.EveryChange);
    }

    [Theory]
    // Match: |diff| >= 1 TL
    [InlineData(100, 99, true)]      // 1 TL düşüş — sınır
    [InlineData(100, 101, true)]     // 1 TL artış — sınır (artış da match)
    [InlineData(500, 450, true)]     // 50 TL düşüş
    [InlineData(100, 200, true)]     // büyük artış
    public void IsMatch_returns_true_when_change_is_at_least_one_lira(decimal oldPrice, decimal newPrice, bool expected)
    {
        // ruleValue bu strateji için kullanılmaz; herhangi bir değer geçilebilir
        _sut.IsMatch(oldPrice, newPrice, ruleValue: 0).Should().Be(expected);
    }

    [Theory]
    // No match: |diff| < 1 TL
    [InlineData(100, 100)]           // değişim yok
    [InlineData(100, 99.5)]          // 0.5 TL düşüş — eşik altı
    [InlineData(100, 100.5)]         // 0.5 TL artış — eşik altı
    [InlineData(50.25, 50.5)]        // 0.25 TL artış — eşik altı
    public void IsMatch_returns_false_when_change_is_below_one_lira(decimal oldPrice, decimal newPrice)
    {
        _sut.IsMatch(oldPrice, newPrice, ruleValue: 0).Should().BeFalse();
    }
}
