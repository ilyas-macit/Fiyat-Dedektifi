using Entities.Concretes;

namespace Business.Abstracts;

public interface IProductRuleService
{
    Task<ProductRule?> GetByIdAsync(Guid id);
    Task<IList<ProductRule>> GetAllByProductIdAsync(Guid productId);
    Task AddAsync(ProductRule rule);
    Task UpdateAsync(ProductRule rule);
    Task DeleteAsync(ProductRule rule);
}
