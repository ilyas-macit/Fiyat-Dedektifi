using Business.Abstracts;
using Entities.Concretes;
using Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers;

public class CreateRuleDto
{
    public Guid ProductId { get; set; }
    public RuleType RuleType { get; set; }
    public decimal Value { get; set; }
}

public class UpdateRuleDto
{
    public RuleType RuleType { get; set; }
    public decimal Value { get; set; }
    public bool IsActive { get; set; }
}

public class RuleDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public RuleType RuleType { get; set; }
    public decimal Value { get; set; }
    public bool IsActive { get; set; }
}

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

        var rules = await _productRuleService.GetAllByProductIdAsync(productId);
        
        var ruleDtos = rules.Select(r => new RuleDto
        {
            Id = r.Id,
            ProductId = r.ProductId,
            RuleType = r.RuleType,
            Value = r.Value,
            IsActive = r.IsActive
        }).ToList();
        
        return Ok(ruleDtos);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRule([FromBody] CreateRuleDto dto)
    {
        var userId = GetUserId();
        var product = await _productService.GetByIdAsync(dto.ProductId);

        if (product == null || product.UserId != userId)
            return NotFound("Ürün bulunamadı veya yetkiniz yok.");

        var rule = new ProductRule
        {
            Id = Guid.NewGuid(),
            ProductId = dto.ProductId,
            RuleType = dto.RuleType,
            Value = dto.Value,
            IsActive = true
        };

        await _productRuleService.AddAsync(rule);
        
        var responseDto = new RuleDto
        {
            Id = rule.Id,
            ProductId = rule.ProductId,
            RuleType = rule.RuleType,
            Value = rule.Value,
            IsActive = rule.IsActive
        };
        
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

        rule.RuleType = dto.RuleType;
        rule.Value = dto.Value;
        rule.IsActive = dto.IsActive;

        await _productRuleService.UpdateAsync(rule);

        var responseDto = new RuleDto
        {
            Id = rule.Id,
            ProductId = rule.ProductId,
            RuleType = rule.RuleType,
            Value = rule.Value,
            IsActive = rule.IsActive
        };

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

        rule.IsActive = !rule.IsActive;
        await _productRuleService.UpdateAsync(rule);

        return Ok(new { Message = rule.IsActive ? "Kural aktif edildi." : "Kural duraklatıldı.", IsActive = rule.IsActive });
    }
}
