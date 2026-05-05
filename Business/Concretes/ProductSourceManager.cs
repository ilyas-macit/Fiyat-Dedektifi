using AutoMapper;
using Business.Abstracts;
using Business.Dtos;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Concretes;

public class ProductSourceManager : IProductSourceService
{
    private readonly IProductSourceRepository _sourceRepository;
    private readonly IMapper _mapper;

    public ProductSourceManager(IProductSourceRepository sourceRepository, IMapper mapper)
    {
        _sourceRepository = sourceRepository;
        _mapper = mapper;
    }

    public async Task<IList<SourceDto>> GetAllByProductIdAsync(Guid productId)
    {
        var sources = await _sourceRepository.GetAllAsync(s => s.ProductId == productId);
        return _mapper.Map<IList<SourceDto>>(sources);
    }

    public async Task<SourceDto> AddAsync(Guid productId,AddSourceDto dto)
    {
        var source = _mapper.Map<ProductSource>(dto);
        source.Id = Guid.NewGuid();
        source.LastCheckDate = DateTime.UtcNow;
        source.ProductId = productId;
        await _sourceRepository.AddAsync(source);
        await _sourceRepository.SaveChangesAsync();
        
        return _mapper.Map<SourceDto>(source);
    }

    public async Task DeleteAsync(Guid id)
    {
        var source = await _sourceRepository.GetAsync(s => s.Id == id);
        if (source != null)
        {
            _sourceRepository.Delete(source);
            await _sourceRepository.SaveChangesAsync();
        }
    }

    public async Task<ProductSource?> GetByIdAsync(Guid id)
    {
        return await _sourceRepository.GetAsync(s => s.Id == id);
    }
}
