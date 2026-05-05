using Entities.Enums;

namespace Business.Dtos;

public class AddSourceDto
{
    public PlatformType Platform { get; set; }
    public string ProductUrl { get; set; } = null!;
}
