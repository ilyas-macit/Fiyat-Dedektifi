using Business.Abstracts;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Concretes;

public class NotificationLogManager : INotificationLogService
{
    private readonly INotificationLogRepository _notificationLogRepository;

    public NotificationLogManager(INotificationLogRepository notificationLogRepository)
    {
        _notificationLogRepository = notificationLogRepository;
    }

    public async Task<NotificationLog?> GetByIdAsync(long id)
    {
        return await _notificationLogRepository.GetAsync(n => n.Id == id);
    }

    public async Task<IList<NotificationLog>> GetAllAsync()
    {
        return await _notificationLogRepository.GetAllAsync();
    }

    public async Task AddAsync(NotificationLog notificationLog)
    {
        await _notificationLogRepository.AddAsync(notificationLog);
        await _notificationLogRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(NotificationLog notificationLog)
    {
        _notificationLogRepository.Update(notificationLog);
        await _notificationLogRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(NotificationLog notificationLog)
    {
        _notificationLogRepository.Delete(notificationLog);
        await _notificationLogRepository.SaveChangesAsync();
    }
}
