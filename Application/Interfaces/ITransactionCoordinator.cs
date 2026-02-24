namespace Application.Interfaces
{
    public interface ITransactionCoordinator
    {
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct = default);
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action, CancellationToken ct = default);
    }
}
