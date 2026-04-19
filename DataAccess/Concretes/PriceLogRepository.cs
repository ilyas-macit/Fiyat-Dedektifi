using DataAccess.Abstracts;
using DataAccess.Contexts;
using Entities.Concretes;

namespace DataAccess.Concretes;

public class PriceLogRepository : Repository<PriceLog>, IPriceLogRepository
{
    public PriceLogRepository(AppDbContext context) : base(context)
    {
    }
}
