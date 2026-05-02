using Business.Scraping.Concretes;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Unit.Scraping;

public class TrendyolScraperParsingTests
{
    private readonly TrendyolScraper _sut = new();

    [Theory]
    [InlineData("trendyol_jsonld.html", 1250.50)]    // YÖNTEM 1: application/ld+json
    [InlineData("trendyol_jsstate.html", 1499.99)]   // YÖNTEM 2: __INITIAL_STATE__ JS objesi (discountedPrice.value)
    [InlineData("trendyol_dom_class.html", 1250.50)] // YÖNTEM 3: prc-dsc CSS class
    [InlineData("trendyol_fallback.html", 999.00)]   // YÖNTEM 4: ham "price": regex fallback
    public void ParsePriceFromHtml_extracts_price_via_each_strategy(string fixture, decimal expected)
    {
        var html = LoadFixture(fixture);

        var price = _sut.ParsePriceFromHtml(html);

        price.Should().Be(expected);
    }

    [Fact]
    public void ParsePriceFromHtml_throws_when_no_strategy_matches()
    {
        var html = LoadFixture("trendyol_outofstock.html");

        var act = () => _sut.ParsePriceFromHtml(html);

        act.Should().Throw<Exception>()
            .WithMessage("*Trendyol*");
    }

    [Fact]
    public void ParsePriceFromHtml_throws_for_empty_html()
    {
        var act = () => _sut.ParsePriceFromHtml(string.Empty);

        act.Should().Throw<Exception>();
    }

    private static string LoadFixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Scraping", "Fixtures", name));
}
