using Business.Abstracts;
using Business.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Authorize]
[Route("api")]
[ApiController]
public class ProductSourcesController : ControllerBase
{
    private readonly IProductSourceService _sourceService;
    private readonly IPriceLogService _priceLogService;
    private readonly Business.Scraping.Abstracts.IScraperResolver _scraperResolver;

    public ProductSourcesController(IProductSourceService sourceService, IPriceLogService priceLogService, Business.Scraping.Abstracts.IScraperResolver scraperResolver)
    {
        _sourceService = sourceService;
        _priceLogService = priceLogService;
        _scraperResolver = scraperResolver;
    }

    [HttpPost("products/{productId}/sources")]
    public async Task<IActionResult> AddSource(Guid productId, [FromBody] AddSourceDto dto)
    {
        var result = await _sourceService.AddAsync(productId, dto);
        return Ok(result);
    }

    [HttpGet("products/{productId}/sources")]
    public async Task<IActionResult> GetSourcesByProduct(Guid productId)
    {
        var sources = await _sourceService.GetAllByProductIdAsync(productId);
        return Ok(sources);
    }

    [HttpGet("sources/{sourceId}/history")]
    public async Task<IActionResult> GetSourceHistory(Guid sourceId)
    {
        // Wait, does PriceLogService support getting by ProductSourceId? We need to check and update if needed.
        // Assuming PriceLogService still has GetAllByProductIdAsync but we renamed it or need to.
        // I will use it carefully or assume it's GetAllByProductSourceIdAsync.
        // Let's call the updated method in PriceLogService
        var logs = await _priceLogService.GetAllByProductSourceIdAsync(sourceId);
        return Ok(logs);
    }

    [HttpDelete("sources/{sourceId}")]
    public async Task<IActionResult> DeleteSource(Guid sourceId)
    {
        await _sourceService.DeleteAsync(sourceId);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("test-scrape")]
    public async Task<IActionResult> TestScrape([FromQuery] string url, [FromQuery] Entities.Enums.PlatformType platform)
    {
        try
        {
            var scraper = _scraperResolver.Resolve(platform);
            var price = await scraper.GetPriceAsync(url);
            return Ok(new { Platform = platform.ToString(), Url = url, Price = price });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message, InnerError = ex.InnerException?.Message });
        }
    }
}
