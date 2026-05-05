using Entities.Enums;

namespace Business.Dtos;

public class SourceDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public PlatformType Platform { get; set; }
    public string ProductUrl { get; set; } = null!;
    public decimal LastScrapedPrice { get; set; }
    public DateTime LastCheckDate { get; set; }
}
