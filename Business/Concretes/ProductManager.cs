using Business.Abstracts;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Concretes;

public class ProductManager : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductManager(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _productRepository.GetAsync(p => p.Id == id);
    }

    public async Task<IList<Product>> GetAllByUserIdAsync(Guid userId)
    {
        return await _productRepository.GetAllAsync(p => p.UserId == userId);
    }

    public async Task<IList<Product>> GetAllAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task AddAsync(Product product)
    {
        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _productRepository.Update(product);
        await _productRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _productRepository.Delete(product);
        await _productRepository.SaveChangesAsync();
    }
}
