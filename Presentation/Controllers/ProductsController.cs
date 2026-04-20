using Business.Abstracts;
using Business.Scraping.Abstracts;
using Business.Dtos;
using Entities.Concretes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IPriceLogService _priceLogService;
    private readonly IScraperResolver _scraperResolver;

    public ProductsController(IProductService productService, IPriceLogService priceLogService, IScraperResolver scraperResolver)
    {
        _productService = productService;
        _priceLogService = priceLogService;
        _scraperResolver = scraperResolver;
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null ? Guid.Parse(claim.Value) : Guid.Empty;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();
        var products = await _productService.GetAllByUserIdAsync(userId);
        
        var dtoList = products.Select(p => new ProductListDto
        {
            Id = p.Id,
            ProductName = p.ProductName,
            ProductUrl = p.ProductUrl,
            CurrentPrice = p.CurrentPrice,
            Platform = p.Platform.ToString(),
            IsActive = p.IsActive,
            LastCheckDate = p.LastCheckDate
        }).ToList();

        return Ok(dtoList);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(id);

        if (product == null || product.UserId != userId)
            return NotFound("Ürün bulunamadı veya yetkiniz yok.");

        var priceLogs = await _priceLogService.GetAllByProductIdAsync(id);

        var detailDto = new ProductDetailDto
        {
            Id = product.Id,
            ProductName = product.ProductName,
            ProductUrl = product.ProductUrl,
            CurrentPrice = product.CurrentPrice,
            Platform = product.Platform.ToString(),
            IsActive = product.IsActive,
            LastCheckDate = product.LastCheckDate,
            PriceHistory = priceLogs.OrderByDescending(p => p.CreatedAt).Select(p => new PriceLogDto
            {
                Price = p.Price,
                CreatedAt = p.CreatedAt
            }).ToList()
        };

        return Ok(detailDto);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct([FromBody] AddProductDto dto)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            UserId = GetUserId(),
            ProductUrl = dto.ProductUrl,
            ProductName = dto.ProductName,
            Platform = dto.Platform,
            CurrentPrice = 0, // İlk eklendiğinde 0 veya scraper tetiklenecek
            LastCheckDate = DateTime.UtcNow,
            IsActive = true
        };

        await _productService.AddAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.Id);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(id);

        if (product == null || product.UserId != userId)
            return NotFound("Ürün bulunamadı veya yetkiniz yok.");

        await _productService.DeleteAsync(product);
        return NoContent();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ToggleStatus(Guid id)
    {
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(id);

        if (product == null || product.UserId != userId)
            return NotFound("Ürün bulunamadı veya yetkiniz yok.");

        product.IsActive = !product.IsActive;
        await _productService.UpdateAsync(product);
        
        return Ok(new { Message = product.IsActive ? "Takip başlatıldı." : "Takip durduruldu.", IsActive = product.IsActive });
    }

    [HttpPost("{id}/scrape")]
    public async Task<IActionResult> ScrapeProduct(Guid id)
    {
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(id);

        if (product == null || product.UserId != userId)
            return NotFound("Ürün bulunamadı veya yetkiniz yok.");

        try 
        {
            var scraper = _scraperResolver.Resolve(product.Platform);
            decimal newPrice = await scraper.GetPriceAsync(product.ProductUrl);

            // Update Product details
            product.CurrentPrice = newPrice;
            product.LastCheckDate = DateTime.UtcNow;
            await _productService.UpdateAsync(product);

            // Add history log
            var priceLog = new PriceLog 
            {
                ProductId = product.Id,
                Price = newPrice,
                CreatedAt = DateTime.UtcNow
            };
            await _priceLogService.AddAsync(priceLog);

            return Ok(new { Message = "Kazıma başarılı", Price = newPrice });
        }
        catch(Exception ex)
        {
            return BadRequest(new { Message = "Kazıma sırasında bir hata oluştu.", Error = ex.Message });
        }
    }
}
