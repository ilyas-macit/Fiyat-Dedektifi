using Entities.Enums;

namespace Business.Dtos;

public class AddProductDto
{
    public string ProductName { get; set; } = "İsimsiz Ürün";
    public decimal CurrentPrice { get; set; }
}
