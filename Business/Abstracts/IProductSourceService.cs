using Business.Dtos;
using Entities.Concretes;

namespace Business.Abstracts;

public interface IProductSourceService
{
    Task<IList<SourceDto>> GetAllByProductIdAsync(Guid productId);
    Task<SourceDto> AddAsync(Guid productId, AddSourceDto dto);
    Task DeleteAsync(Guid id);
    Task<ProductSource?> GetByIdAsync(Guid id);
}
