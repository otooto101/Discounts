using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Transactions
{
    public class TransactionCoordinator : ITransactionCoordinator
    {
        private readonly DiscountsDbContext _context;

        public TransactionCoordinator(DiscountsDbContext context)
        {
            _context = context;
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(ct);

                await action();

                await transaction.CommitAsync(ct);
            });
        }

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync(ct);

                T result = await action();

                await transaction.CommitAsync(ct);

                return result;
            });
        }
    }
}