namespace Business.Dtos;

public class ProductListDto
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = null!;
    public string ProductUrl { get; set; } = null!;
    public decimal CurrentPrice { get; set; }
    public string Platform { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime LastCheckDate { get; set; }
}
