using Application.Interfaces;

namespace Persistence.UnitOfWork
{
    public class IdentityUnitOfWork : BaseUnitOfWork<DiscountsDbContext>, IDiscountsUnitOfWork
    {
        public IdentityUnitOfWork(DiscountsDbContext context) : base(context)
        {
        }
    }
}
