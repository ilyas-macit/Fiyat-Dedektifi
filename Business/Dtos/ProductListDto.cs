namespace Business.Dtos;

public class ProductListDto
{
    public Guid Id { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal CurrentPrice { get; set; }
    public decimal LastSourcePrice { get; set; }
    public bool IsActive { get; set; }
    //public List<SourceDto> Sources { get; set; } = new();
}
