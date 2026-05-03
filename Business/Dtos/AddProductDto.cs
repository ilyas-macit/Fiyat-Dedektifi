using Entities.Enums;

namespace Business.Dtos;

public class AddProductDto
{
    public string ProductUrl { get; set; } = null!;
    public string ProductName { get; set; } = "İsimsiz Ürün";
    public PlatformType Platform { get; set; }
    public decimal CurrentPrice { get; set; }
}
