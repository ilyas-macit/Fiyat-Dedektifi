using Entities.Abstracts;

namespace Entities.Concretes;

public class PriceLog : IEntity
{
    public long Id { get; set; }
    public Guid ProductId { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual Product Product { get; set; } = null!;
}
