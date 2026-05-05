using Business.Abstracts;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Concretes;

public class PriceLogManager : IPriceLogService
{
    private readonly IPriceLogRepository _priceLogRepository;

    public PriceLogManager(IPriceLogRepository priceLogRepository)
    {
        _priceLogRepository = priceLogRepository;
    }

    public async Task<PriceLog?> GetByIdAsync(long id)
    {
        return await _priceLogRepository.GetAsync(p => p.Id == id);
    }

    public async Task<IList<PriceLog>> GetAllByProductSourceIdAsync(Guid productSourceId)
    {
        return await _priceLogRepository.GetAllAsync(p => p.ProductSourceId == productSourceId);
    }

    public async Task<IList<PriceLog>> GetAllAsync()
    {
        return await _priceLogRepository.GetAllAsync();
    }

    public async Task AddAsync(PriceLog priceLog)
    {
        await _priceLogRepository.AddAsync(priceLog);
        await _priceLogRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(PriceLog priceLog)
    {
        _priceLogRepository.Update(priceLog);
        await _priceLogRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(PriceLog priceLog)
    {
        _priceLogRepository.Delete(priceLog);
        await _priceLogRepository.SaveChangesAsync();
    }
}
