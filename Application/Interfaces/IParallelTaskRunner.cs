using MediatR;

namespace Application.Interfaces
{
    public interface IParallelTaskRunner
    {
        Task<TResult> RunAsync<TRepo, TResult>(
                Func<TRepo, Task<TResult>> task,
                CancellationToken ct = default) where TRepo : notnull;
    }
}
