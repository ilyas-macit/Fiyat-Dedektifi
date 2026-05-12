using Business.Scraping.Abstracts;
using Entities.Enums;
using HtmlAgilityPack;
using System.Text.RegularExpressions;

namespace Business.Scraping.Concretes;

public class TrendyolScraper : IScraperService
{
    private readonly HttpClient _httpClient;

    public TrendyolScraper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public PlatformType Platform => PlatformType.Trendyol;

    public async Task<decimal> GetPriceAsync(string url)
    {
        // Headers to simulate a real browser to bypass 403 / bot detection
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
        _httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Not_A Brand\";v=\"8\", \"Chromium\";v=\"120\", \"Google Chrome\";v=\"120\"");
        _httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
        _httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
        _httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
        _httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
        _httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");
        _httpClient.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
        _httpClient.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");

        var html = await _httpClient.GetStringAsync(url);
        return ParsePriceFromHtml(html);
    }

    /// <summary>
    /// HTML içeriğinden fiyat bilgisini çıkarır. HTTP bağımlılığı yoktur, test edilebilir.
    /// 4 farklı strateji sırayla denenir; ilk başarılı olan döner.
    /// </summary>
    public decimal ParsePriceFromHtml(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // YÖNTEM 1: application/ld+json bloğu içerisinde "price" araması (En net SEO verisi)
        var scriptNodes = doc.DocumentNode.SelectNodes("//script[@type='application/ld+json']");
        if (scriptNodes != null)
        {
            foreach (var node in scriptNodes)
            {
                var content = node.InnerText;
                if (content.Contains("\"Product\"") || content.Contains("\"@type\":\"Product\""))
                {
                    var match = Regex.Match(content, @"\""price\""\s*:\s*\""?([0-9]+(?:\.[0-9]+)?)\""?");
                    if (match.Success && decimal.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
                    {
                        return price;
                    }
                }
            }
        }

        // YÖNTEM 2: Trendyol'un __INITIAL_STATE__ gibi global JS objeleri içerisindeki "sellingPrice" veya "discountedPrice" verileri
        // Örnek: "discountedPrice":{"text":"1.250,50 TL","value":1250.5}
        var jsPricePatterns = new[]
        {
            @"\""discountedPrice\""\s*:\s*\{[^}]*\""value\""\s*:\s*([0-9]+(?:\.[0-9]+)?)",
            @"\""sellingPrice\""\s*:\s*\{[^}]*\""value\""\s*:\s*([0-9]+(?:\.[0-9]+)?)",
            @"\""price\""\s*:\s*\{[^}]*\""value\""\s*:\s*([0-9]+(?:\.[0-9]+)?)"
        };

        foreach (var pattern in jsPricePatterns)
        {
            var match = Regex.Match(html, pattern, RegexOptions.IgnoreCase);
            if (match.Success && decimal.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
            {
                if (price > 0) return price; // Bazen 0 olabiliyor out of stock durumunda
            }
        }

        // YÖNTEM 3: DOM içindeki CSS sınıflarından yakalama. Trendyol indirimli fiyat için prc-dsc kullanır.
        // Bazen prc-slg (üstü çizili olmayan normal fiyat) classı dönebilir.
        var priceNode = doc.DocumentNode.SelectSingleNode("//span[contains(@class, 'prc-dsc')]")
                     ?? doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'prc-dsc')]")
                     ?? doc.DocumentNode.SelectSingleNode("//span[contains(@class, 'prc-slg')]");

        if (priceNode != null)
        {
            var priceText = priceNode.InnerText; // "1.250,50 TL" gibi
            var cleanedPrice = CleanPriceString(priceText);
            if (cleanedPrice > 0)
                return cleanedPrice;
        }

        // YÖNTEM 4: En kaba tabirle "price": 1250.50 eşleşmesine bakan genel bir arama (Kapsamlı fallback)
        var altMatch = Regex.Match(html, @"\""price\""\s*:\s*([0-9]+(?:\.[0-9]+)?)", RegexOptions.IgnoreCase);
        if (altMatch.Success && decimal.TryParse(altMatch.Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal fallbackPrice))
        {
            if (fallbackPrice > 0) return fallbackPrice;
        }

        throw new Exception("Trendyol: Fiyat bilgisi DOM içinde veya JSON-LD verilerinde bulunamadı. HTML yapısı değişmiş veya ürün tükenmiş olabilir.");
    }

    /// <summary>
    /// String halindeki para birimi metnini (örn: "1.250,50 TL" -> 1250.50) decimal'e çevirir.
    /// </summary>
    private decimal CleanPriceString(string priceText)
    {
        // TL, boşluk ve diğer karakterleri temizle. Yalnızca rakam, virgül ve nokta kalsın.
        var cleanString = Regex.Replace(priceText, @"[^\d.,]", "");
        
        // Türkçe formatında "1.250,50" olarak geliyorsa kültüre uygun parse et
        // Nokta binlik ayırıcı, virgül kuruş ayırıcıdır.
        if (decimal.TryParse(cleanString, System.Globalization.NumberStyles.Any, new System.Globalization.CultureInfo("tr-TR"), out decimal priceTr))
        {
            return priceTr;
        }

        // Eğer bir şekilde Invariant culture gibi "1250.50" işlendiyse
        if (decimal.TryParse(cleanString, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal priceInv))
        {
            return priceInv;
        }

        return 0;
    }
}
