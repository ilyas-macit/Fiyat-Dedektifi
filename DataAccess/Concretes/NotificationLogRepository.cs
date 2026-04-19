using DataAccess.Abstracts;
using DataAccess.Contexts;
using Entities.Concretes;

namespace DataAccess.Concretes;

public class NotificationLogRepository : Repository<NotificationLog>, INotificationLogRepository
{
    public NotificationLogRepository(AppDbContext context) : base(context)
    {
    }
}
