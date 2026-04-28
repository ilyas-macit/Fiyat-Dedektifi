using Business.Abstracts;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Concretes;

public class ProductRuleManager : IProductRuleService
{
    private readonly IProductRuleRepository _productRuleRepository;

    public ProductRuleManager(IProductRuleRepository productRuleRepository)
    {
        _productRuleRepository = productRuleRepository;
    }

    public async Task<ProductRule?> GetByIdAsync(Guid id)
    {
        return await _productRuleRepository.GetAsync(r => r.Id == id);
    }

    public async Task<IList<ProductRule>> GetAllByProductIdAsync(Guid productId)
    {
        return await _productRuleRepository.GetAllAsync(r => r.ProductId == productId);
    }

    public async Task AddAsync(ProductRule rule)
    {
        await _productRuleRepository.AddAsync(rule);
        await _productRuleRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(ProductRule rule)
    {
        _productRuleRepository.Update(rule);
        await _productRuleRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(ProductRule rule)
    {
        _productRuleRepository.Delete(rule);
        await _productRuleRepository.SaveChangesAsync();
    }
}
