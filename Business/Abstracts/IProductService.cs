using Entities.Concretes;

namespace Business.Abstracts;

public interface IProductService
{
    Task<Product?> GetByIdAsync(Guid id);
    Task<IList<Product>> GetAllByUserIdAsync(Guid userId);
    Task<IList<Product>> GetAllAsync();
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
}
