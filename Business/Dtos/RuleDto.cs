using Entities.Enums;

namespace Business.Dtos;

public class RuleDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public RuleType RuleType { get; set; }
    public decimal Value { get; set; }
    public bool IsActive { get; set; }
}
