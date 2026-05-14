using Entities.Abstracts;
using Entities.Enums;

namespace Entities.Concretes;

public class Product : IEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal CurrentPrice { get; set; }
    public decimal LastSourcePrice { get; set; }
    public bool IsActive { get; set; }  

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<ProductSource> Sources { get; set; } = new List<ProductSource>();
    public virtual ICollection<NotificationLog> NotificationLogs { get; set; } = new List<NotificationLog>();
    public virtual ICollection<ProductRule> Rules { get; set; } = new List<ProductRule>();
}
