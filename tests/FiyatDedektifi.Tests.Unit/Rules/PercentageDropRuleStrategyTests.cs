using Business.Rules;
using Entities.Enums;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Unit.Rules;

public class PercentageDropRuleStrategyTests
{
    private readonly PercentageDropRuleStrategy _sut = new();

    [Fact]
    public void RuleType_should_be_PercentageDrop()
    {
        _sut.RuleType.Should().Be(RuleType.PercentageDrop);
    }

    [Theory]
    [InlineData(100, 80, 20, true)]    // %20 düşüş, threshold %20 -> match (sınır)
    [InlineData(100, 80, 25, false)]   // %20 düşüş, threshold %25 -> no match
    [InlineData(100, 90, 10, true)]    // %10 düşüş, threshold %10 -> match (sınır)
    [InlineData(100, 50, 50, true)]    // %50 düşüş -> match
    [InlineData(200, 100, 50, true)]   // %50 düşüş, farklı baz -> match
    [InlineData(100, 99, 1, true)]     // %1 düşüş, threshold %1 -> match
    public void IsMatch_returns_true_when_drop_meets_threshold(decimal oldPrice, decimal newPrice, decimal threshold, bool expected)
    {
        _sut.IsMatch(oldPrice, newPrice, threshold).Should().Be(expected);
    }

    [Theory]
    [InlineData(100, 110, 5)]   // fiyat arttı -> drop% negatif -> no match
    [InlineData(100, 200, 10)]  // fiyat iki katına çıktı -> no match
    public void IsMatch_returns_false_when_price_increased(decimal oldPrice, decimal newPrice, decimal threshold)
    {
        _sut.IsMatch(oldPrice, newPrice, threshold).Should().BeFalse();
    }

    [Fact]
    public void IsMatch_returns_false_when_oldPrice_is_zero()
    {
        // Sıfıra bölme koruması — kod 'if (oldPrice <= 0) return false;' içeriyor
        _sut.IsMatch(oldPrice: 0, newPrice: 50, ruleValue: 10).Should().BeFalse();
    }

    [Fact]
    public void IsMatch_returns_false_when_oldPrice_is_negative()
    {
        // Beklenmeyen veri — guard çalışmalı
        _sut.IsMatch(oldPrice: -10, newPrice: 50, ruleValue: 10).Should().BeFalse();
    }
}
