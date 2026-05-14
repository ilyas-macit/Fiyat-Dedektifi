using Business.Abstracts;
using AutoMapper;
using Business.Dtos;
using DataAccess.Abstracts;
using Entities.Concretes;
using Microsoft.EntityFrameworkCore;

namespace Business.Concretes;

public class ProductManager : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly IPriceLogService _priceLogService;

    public ProductManager(IProductRepository productRepository, IMapper mapper, IPriceLogService priceLogService)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _priceLogService = priceLogService;
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _productRepository.GetAsync(p => p.Id == id);
    }

    public async Task<ProductDetailDto?> GetProductDetailByIdAsync(Guid id)
    {
        var product = await _productRepository.GetAsync(p => p.Id == id, q => q.Include(p => p.Sources));
        if (product == null) return null;

        // AutoMapper will map the Sources since they are eagerly loaded if we update the repository call.
        // Or we can load them manually here if not eager loaded.
        // Let's assume we load them via a separate service call if needed, or update _productRepository to include them.
        // Actually, since we need Rules and Sources, it's better to eager load them or fetch separately.
        
        return _mapper.Map<ProductDetailDto>(product);
    }

    public async Task<IList<ProductListDto>> GetAllByUserIdAsync(Guid userId)
    {
        var products = await _productRepository.GetAllAsync(p => p.UserId == userId);
        return _mapper.Map<IList<ProductListDto>>(products);
    }

    public async Task<IList<Product>> GetAllAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<IList<Product>> GetActiveProductsWithSourcesAsync()
    {
        return await _productRepository.GetAllAsync(
            p => p.IsActive, 
            query => Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.Include(query, p => p.Sources)
        );
    }

    public async Task<Guid> AddAsync(AddProductDto dto, Guid userId)
    {
        var product = _mapper.Map<Product>(dto);
        product.Id = Guid.NewGuid();
        product.UserId = userId;
        product.IsActive = true;
        product.LastSourcePrice = product.CurrentPrice;
        
        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();
        return product.Id;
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
