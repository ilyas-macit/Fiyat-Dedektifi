namespace Entities;

public class PriceLog
{
    public long Id { get; set; }
    public Guid ProductId { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual Product Product { get; set; } = null!;
}
