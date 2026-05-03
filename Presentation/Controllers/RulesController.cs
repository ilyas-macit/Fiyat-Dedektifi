using Business.Abstracts;
using Entities.Concretes;
using Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers;

using Business.Dtos;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RulesController : ControllerBase
{
    private readonly IProductRuleService _productRuleService;
    private readonly IProductService _productService;

    public RulesController(IProductRuleService productRuleService, IProductService productService)
    {
        _productRuleService = productRuleService;
        _productService = productService;
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null ? Guid.Parse(claim.Value) : Guid.Empty;
    }

    [HttpGet("/api/products/{productId}/rules")]
    public async Task<IActionResult> GetRulesByProductId(Guid productId)
    {
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(productId);

        if (product == null || product.UserId != userId)
            return NotFound("Ürün bulunamadı veya yetkiniz yok.");

        var ruleDtos = await _productRuleService.GetAllByProductIdAsync(productId);
        
        return Ok(ruleDtos);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRule([FromBody] CreateRuleDto dto)
    {
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(dto.ProductId);

        if (product == null || product.UserId != userId)
            return NotFound("Ürün bulunamadı veya yetkiniz yok.");

        var responseDto = await _productRuleService.AddAsync(dto);
        
        return Ok(responseDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRule(Guid id, [FromBody] UpdateRuleDto dto)
    {
        var rule = await _productRuleService.GetByIdAsync(id);
        if (rule == null)
            return NotFound("Kural bulunamadı.");

        // Check ownership
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(rule.ProductId);
        if (product == null || product.UserId != userId)
            return Unauthorized("Bu kuralı güncelleme yetkiniz yok.");

        var responseDto = await _productRuleService.UpdateAsync(id, dto);

        return Ok(responseDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRule(Guid id)
    {
        var rule = await _productRuleService.GetByIdAsync(id);
        if (rule == null)
            return NotFound("Kural bulunamadı.");

        // Check ownership
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(rule.ProductId);
        if (product == null || product.UserId != userId)
            return Unauthorized("Bu kuralı silme yetkiniz yok.");

        await _productRuleService.DeleteAsync(rule);
        return NoContent();
    }

    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> ToggleRuleStatus(Guid id)
    {
        var rule = await _productRuleService.GetByIdAsync(id);
        if (rule == null)
            return NotFound("Kural bulunamadı.");

        // Check ownership
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(rule.ProductId);
        if (product == null || product.UserId != userId)
            return Unauthorized("Bu kuralı güncelleme yetkiniz yok.");

        await _productRuleService.ToggleStatusAsync(id);

        var updatedRule = await _productRuleService.GetByIdAsync(id);
        return Ok(new { Message = updatedRule!.IsActive ? "Kural aktif edildi." : "Kural duraklatıldı.", IsActive = updatedRule.IsActive });
    }
}
