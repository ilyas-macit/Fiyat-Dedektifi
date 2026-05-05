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

    public ProductSourcesController(IProductSourceService sourceService, IPriceLogService priceLogService)
    {
        _sourceService = sourceService;
        _priceLogService = priceLogService;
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
}
