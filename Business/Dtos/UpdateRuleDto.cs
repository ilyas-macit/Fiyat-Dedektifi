using Entities.Enums;

namespace Business.Dtos;

public class UpdateRuleDto
{
    public RuleType RuleType { get; set; }
    public decimal Value { get; set; }
    public bool IsActive { get; set; }
}
