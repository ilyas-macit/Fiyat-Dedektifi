using Entities.Abstracts;

namespace Entities.Concretes;

public class NotificationLog : IEntity
{
    public long Id { get; set; }
    public Guid ProductId { get; set; }
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public DateTime SentAt { get; set; }

    // Navigation properties
    public virtual Product Product { get; set; } = null!;
}
