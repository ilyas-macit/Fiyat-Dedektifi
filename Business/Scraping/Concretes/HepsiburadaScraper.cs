using Business.Scraping.Abstracts;
using Entities.Enums;

namespace Business.Scraping.Concretes;

public class HepsiburadaScraper : IScraperService
{
    private readonly HttpClient _httpClient;

    public HepsiburadaScraper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public PlatformType Platform => PlatformType.Hepsiburada;

    public async Task<decimal> GetPriceAsync(string url)
    {
        throw new NotImplementedException("Hepsiburada kazıma servisi için DOM stratejisi daha sonra eklenecek.");
    }
}
