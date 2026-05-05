using Entities.Concretes;

using Business.Dtos;

namespace Business.Abstracts;

public interface IProductService
{
    Task<Product?> GetByIdAsync(Guid id);
    Task<ProductDetailDto?> GetProductDetailByIdAsync(Guid id);
    Task<IList<ProductListDto>> GetAllByUserIdAsync(Guid userId);
    Task<IList<Product>> GetAllAsync();
    Task<Guid> AddAsync(AddProductDto dto, Guid userId);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
    Task<IList<Product>> GetActiveProductsWithSourcesAsync();
}
