using Entities.Concretes;

namespace Business.Abstracts;

public interface IPriceLogService
{
    Task<PriceLog?> GetByIdAsync(long id);
    Task<IList<PriceLog>> GetAllByProductIdAsync(Guid productId);
    Task<IList<PriceLog>> GetAllAsync();
    Task AddAsync(PriceLog priceLog);
    Task UpdateAsync(PriceLog priceLog);
    Task DeleteAsync(PriceLog priceLog);
}
