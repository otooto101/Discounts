using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class MerchantRepository : BaseRepository<Merchant, DiscountsDbContext>, IMerchantRepository
    {
        public MerchantRepository(DiscountsDbContext context) : base(context)
        {
        }
    }
}
