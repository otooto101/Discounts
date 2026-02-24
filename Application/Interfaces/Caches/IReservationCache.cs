namespace Application.Interfaces.Caches
{
    public interface IReservationCache
    {
        Task SetReservationAsync(int customerId, int offerId, int minutes);
        Task<bool> HasActiveReservationAsync(int customerId, int offerId);
        Task RemoveReservationAsync(int customerId, int offerId);
        Task<TimeSpan?> GetRemainingTimeAsync(int customerId, int offerId);
    }
}
