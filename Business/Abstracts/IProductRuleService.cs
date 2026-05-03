using Entities.Concretes;

using Business.Dtos;

namespace Business.Abstracts;

public interface IProductRuleService
{
    Task<ProductRule?> GetByIdAsync(Guid id);
    Task<IList<RuleDto>> GetAllByProductIdAsync(Guid productId);
    Task<RuleDto> AddAsync(CreateRuleDto dto);
    Task<RuleDto> UpdateAsync(Guid id, UpdateRuleDto dto);
    Task DeleteAsync(ProductRule rule);
    Task ToggleStatusAsync(Guid id);
}
