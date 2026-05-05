using Entities.Abstracts;
using Entities.Enums;

namespace Entities.Concretes;

public class ProductSource : IEntity
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; } 
    public PlatformType Platform { get; set; }
    public string ProductUrl { get; set; } = null!;
    public decimal LastScrapedPrice { get; set; }
    public DateTime LastCheckDate { get; set; }

    // Navigation properties
    public virtual Product Product { get; set; } = null!;
    public virtual ICollection<PriceLog> PriceLogs { get; set; } = new List<PriceLog>();
}