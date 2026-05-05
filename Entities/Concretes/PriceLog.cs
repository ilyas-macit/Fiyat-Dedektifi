using Entities.Abstracts;

namespace Entities.Concretes;

public class PriceLog : IEntity
{
    public long Id { get; set; }
    public Guid ProductSourceId { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual ProductSource ProductSource { get; set; } = null!;
}
