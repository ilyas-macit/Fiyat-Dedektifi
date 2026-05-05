using DataAccess.Abstracts;
using DataAccess.Contexts;
using Entities.Concretes;

namespace DataAccess.Concretes;

public class ProductSourceRepository : Repository<ProductSource>, IProductSourceRepository
{
    public ProductSourceRepository(AppDbContext context) : base(context)
    {
    }
}
