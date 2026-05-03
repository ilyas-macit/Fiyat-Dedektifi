using Entities.Enums;

namespace Business.Dtos;

public class CreateRuleDto
{
    public Guid ProductId { get; set; }
    public RuleType RuleType { get; set; }
    public decimal Value { get; set; }
}
