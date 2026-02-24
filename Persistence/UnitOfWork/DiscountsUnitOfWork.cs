using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Persistence.Extensions;

namespace Persistence.UnitOfWork
{
    public class DiscountsUnitOfWork : BaseUnitOfWork<DiscountsDbContext>, IDiscountsUnitOfWork
    {
        public DiscountsUnitOfWork(DiscountsDbContext context) : base(context) { }
        public override async Task<int> SaveChangesAsync(CancellationToken ct)
        {
            try
            {
                return await base.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                ex.HandleDbUpdateException();
                throw;
            }
        }
    }
}
