using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Persistence.UnitOfWork
{
    public abstract class BaseUnitOfWork<TContext> : IUnitOfWork where TContext : DbContext
    {
        protected readonly TContext _context;
        protected BaseUnitOfWork(TContext context) => _context = context;

        public virtual async Task<int> SaveChangesAsync(CancellationToken ct)
            => await _context.SaveChangesAsync(ct);
    }
}
