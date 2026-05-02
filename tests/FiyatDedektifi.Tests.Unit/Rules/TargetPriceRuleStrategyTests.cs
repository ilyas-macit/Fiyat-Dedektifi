using Business.Rules;
using Entities.Enums;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Unit.Rules;

public class TargetPriceRuleStrategyTests
{
    private readonly TargetPriceRuleStrategy _sut = new();

    [Fact]
    public void RuleType_should_be_TargetPrice()
    {
        _sut.RuleType.Should().Be(RuleType.TargetPrice);
    }

    [Theory]
    [InlineData(100, 80, 90, true)]    // newPrice 80 <= ruleValue 90 -> match
    [InlineData(100, 90, 90, true)]    // tam sınır: eşit -> match
    [InlineData(100, 95, 90, false)]   // newPrice 95 > 90 -> no match
    [InlineData(100, 50, 200, true)]   // newPrice çok altında -> match
    [InlineData(50, 60, 40, false)]    // fiyat artmış, hedefin üstünde -> no match
    public void IsMatch_compares_new_price_against_target(decimal oldPrice, decimal newPrice, decimal ruleValue, bool expected)
    {
        _sut.IsMatch(oldPrice, newPrice, ruleValue).Should().Be(expected);
    }

    [Fact]
    public void IsMatch_should_ignore_oldPrice()
    {
        // Hedef fiyat kuralı yalnızca yeni fiyatı kontrol etmeli — eski fiyatın etkisi olmamalı
        _sut.IsMatch(oldPrice: 9999, newPrice: 50, ruleValue: 100).Should().BeTrue();
        _sut.IsMatch(oldPrice: 1, newPrice: 150, ruleValue: 100).Should().BeFalse();
    }
}
