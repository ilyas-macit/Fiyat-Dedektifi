using Business.Abstracts;
using AutoMapper;
using Business.Dtos;
using DataAccess.Abstracts;
using Entities.Concretes;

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
        var product = await _productRepository.GetAsync(p => p.Id == id);
        if (product == null) return null;

        var priceLogs = await _priceLogService.GetAllByProductIdAsync(id);
        product.PriceLogs = priceLogs; // AutoMapper uses this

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

    public async Task<Guid> AddAsync(AddProductDto dto, Guid userId)
    {
        var product = _mapper.Map<Product>(dto);
        product.Id = Guid.NewGuid();
        product.UserId = userId;
        product.LastCheckDate = DateTime.UtcNow;
        product.IsActive = true;
        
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
