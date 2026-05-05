namespace Business.Dtos;

public class ProductDetailDto : ProductListDto
{
    // Additional details can be added here if needed, like Rules
    public List<RuleDto> Rules { get; set; } = new();
    public List<SourceDto> Sources { get; set; } = new();
}
