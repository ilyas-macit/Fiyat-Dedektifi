using Entities.Abstracts;
using Entities.Enums;

namespace Entities.Concretes;

public class ProductRule : IEntity
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public RuleType RuleType { get; set; }
    public decimal Value { get; set; }
    public bool IsActive { get; set; }

    public virtual Product Product { get; set; }
}
