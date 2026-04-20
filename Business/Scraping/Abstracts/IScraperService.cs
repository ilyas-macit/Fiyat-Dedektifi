using Entities.Enums;

namespace Business.Scraping.Abstracts;

public interface IScraperService
{
    PlatformType Platform { get; }
    Task<decimal> GetPriceAsync(string url);
}
