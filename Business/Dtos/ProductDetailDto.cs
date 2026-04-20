namespace Business.Dtos;

public class ProductDetailDto : ProductListDto
{
    public List<PriceLogDto> PriceHistory { get; set; } = new();
}
