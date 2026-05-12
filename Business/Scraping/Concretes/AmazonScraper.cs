using Business.Scraping.Abstracts;
using Entities.Enums;

namespace Business.Scraping.Concretes;

public class AmazonScraper : IScraperService
{
    private readonly HttpClient _httpClient;

    public AmazonScraper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public PlatformType Platform => PlatformType.Amazon;

    public async Task<decimal> GetPriceAsync(string url)
    {
        // Amazon genellikle captchaya düşürür, headers (User-Agent vb.) ayarlamak gerekir
        throw new NotImplementedException("Amazon kazıma servisi için DOM stratejisi daha sonra eklenecek.");
    }
}
