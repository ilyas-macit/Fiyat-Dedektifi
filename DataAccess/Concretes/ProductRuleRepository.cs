using DataAccess.Abstracts;
using DataAccess.Contexts;
using Entities.Concretes;

namespace DataAccess.Concretes;

public class ProductRuleRepository : Repository<ProductRule>, IProductRuleRepository
{
    public ProductRuleRepository(AppDbContext context) : base(context)
    {
    }
}
