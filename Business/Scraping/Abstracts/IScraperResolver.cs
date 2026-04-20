using Entities.Enums;

namespace Business.Scraping.Abstracts;

public interface IScraperResolver
{
    IScraperService Resolve(PlatformType platform);
}
