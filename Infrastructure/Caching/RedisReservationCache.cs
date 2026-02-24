using Application.Interfaces.Caches;
using StackExchange.Redis;

namespace Infrastructure.Caching;

public class RedisReservationCache : IReservationCache
{
    private readonly IDatabase _db;
    private const string KeyPrefix = "res:";

    public RedisReservationCache(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task SetReservationAsync(int customerId, int offerId, int minutes)
    {
        var key = BuildKey(customerId, offerId);
        await _db.StringSetAsync(key, "active", TimeSpan.FromMinutes(minutes));
    }

    public async Task<bool> HasActiveReservationAsync(int customerId, int offerId)
    {
        var key = BuildKey(customerId, offerId);
        return await _db.KeyExistsAsync(key);
    }

    public async Task RemoveReservationAsync(int customerId, int offerId)
    {
        var key = BuildKey(customerId, offerId);
        await _db.KeyDeleteAsync(key);
    }

    public async Task<TimeSpan?> GetRemainingTimeAsync(int customerId, int offerId)
    {
        var key = BuildKey(customerId, offerId);
        return await _db.KeyTimeToLiveAsync(key);
    }

    private string BuildKey(int customerId, int offerId)
        => $"{KeyPrefix}cust{customerId}:off{offerId}";
}