namespace Business.Dtos;

public class ProductListDto
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal CurrentPrice { get; set; }
    public decimal MinSourcePrice { get; set; }
    public decimal MaxSourcePrice { get; set; }
    public bool IsActive { get; set; }
    //public List<SourceDto> Sources { get; set; } = new();
}
