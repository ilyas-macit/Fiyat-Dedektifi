using Business.Scraping.Abstracts;
using Entities.Enums;

namespace Business.Scraping.Concretes;

public class ScraperResolver : IScraperResolver
{
    private readonly IEnumerable<IScraperService> _scrapers;

    public ScraperResolver(IEnumerable<IScraperService> scrapers)
    {
        _scrapers = scrapers;
    }

    public IScraperService Resolve(PlatformType platform)
    {
        var scraper = _scrapers.FirstOrDefault(s => s.Platform == platform);
        
        if (scraper == null)
            throw new NotSupportedException($"{platform} platformu için bir kazıyıcı bulunamadı.");
            
        return scraper;
    }
}
