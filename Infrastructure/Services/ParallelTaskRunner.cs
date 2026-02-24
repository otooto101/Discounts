using Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Services
{
    public class ParallelTaskRunner(IServiceScopeFactory scopeFactory) : IParallelTaskRunner
    {
        public async Task<TResult> RunAsync<TRepo, TResult>(
            Func<TRepo, Task<TResult>> task,
            CancellationToken ct = default) where TRepo : notnull
        {
            return await Task.Run(async () =>
            {
                using var scope = scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<TRepo>();
                return await task(repo);
            }, ct);
        }
    }
}
