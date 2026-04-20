using Entities.Concretes;

namespace Business.Abstracts;

public interface INotificationLogService
{
    Task<NotificationLog?> GetByIdAsync(long id);
    Task<IList<NotificationLog>> GetAllAsync();
    Task AddAsync(NotificationLog notificationLog);
    Task UpdateAsync(NotificationLog notificationLog);
    Task DeleteAsync(NotificationLog notificationLog);
}
