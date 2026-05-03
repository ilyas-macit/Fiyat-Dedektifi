using Business.Abstracts;
using AutoMapper;
using Business.Dtos;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Concretes;

public class ProductRuleManager : IProductRuleService
{
    private readonly IProductRuleRepository _productRuleRepository;
    private readonly IMapper _mapper;

    public ProductRuleManager(IProductRuleRepository productRuleRepository, IMapper mapper)
    {
        _productRuleRepository = productRuleRepository;
        _mapper = mapper;
    }

    public async Task<ProductRule?> GetByIdAsync(Guid id)
    {
        return await _productRuleRepository.GetAsync(r => r.Id == id);
    }

    public async Task<IList<RuleDto>> GetAllByProductIdAsync(Guid productId)
    {
        var rules = await _productRuleRepository.GetAllAsync(r => r.ProductId == productId);
        return _mapper.Map<IList<RuleDto>>(rules);
    }

    public async Task<RuleDto> AddAsync(CreateRuleDto dto)
    {
        var rule = _mapper.Map<ProductRule>(dto);
        rule.Id = Guid.NewGuid();
        rule.IsActive = true;
        
        await _productRuleRepository.AddAsync(rule);
        await _productRuleRepository.SaveChangesAsync();
        
        return _mapper.Map<RuleDto>(rule);
    }

    public async Task<RuleDto> UpdateAsync(Guid id, UpdateRuleDto dto)
    {
        var rule = await _productRuleRepository.GetAsync(r => r.Id == id);
        if (rule == null) throw new Exception("Kural bulunamadı.");

        _mapper.Map(dto, rule);
        _productRuleRepository.Update(rule);
        await _productRuleRepository.SaveChangesAsync();

        return _mapper.Map<RuleDto>(rule);
    }

    public async Task DeleteAsync(ProductRule rule)
    {
        _productRuleRepository.Delete(rule);
        await _productRuleRepository.SaveChangesAsync();
    }

    public async Task ToggleStatusAsync(Guid id)
    {
        var rule = await _productRuleRepository.GetAsync(r => r.Id == id);
        if (rule == null) throw new Exception("Kural bulunamadı.");

        rule.IsActive = !rule.IsActive;
        _productRuleRepository.Update(rule);
        await _productRuleRepository.SaveChangesAsync();
    }
}
