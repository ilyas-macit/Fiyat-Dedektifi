using Business.Scraping.Concretes;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Unit.Scraping;

public class TrendyolScraperParsingTests
{
    private readonly TrendyolScraper _sut = new(new HttpClient());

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

    [Fact]
    public async Task TrendyolRealHttpTest()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
        client.DefaultRequestHeaders.Add("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
        client.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Not_A Brand\";v=\"8\", \"Chromium\";v=\"120\", \"Google Chrome\";v=\"120\"");
        client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
        client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");
        client.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
        client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");

        var scraper = new TrendyolScraper(client);
        try 
        {
            var price = await scraper.GetPriceAsync("https://www.trendyol.com/xp-pen/artist-12-2nd-generation-grafik-ekran-tablet-siyah-p-676331457");
            Console.WriteLine("Price: " + price);
        }
        catch (Exception ex)
        {
            var html = await client.GetStringAsync("https://www.trendyol.com/xp-pen/artist-12-2nd-generation-grafik-ekran-tablet-siyah-p-676331457");
            throw new Exception("HTML Snippet: " + html.Substring(0, Math.Min(html.Length, 1000)), ex);
        }
    }
}
