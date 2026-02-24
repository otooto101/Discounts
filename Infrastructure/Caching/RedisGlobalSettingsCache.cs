using Application.Common.Dtos;
using Application.Interfaces.Caches;
using Domain.Entities;
using Mapster;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace Infrastructure.Caching
{
    public class RedisGlobalSettingsCache : IGlobalSettingsCache
    {
        private readonly IDatabase _db;
        private const string SettingsKey = "settings:global";
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly ILogger<RedisGlobalSettingsCache> _logger;
        public RedisGlobalSettingsCache(IConnectionMultiplexer redis, ILogger<RedisGlobalSettingsCache> logger)
        {
            _db = redis.GetDatabase();
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<GlobalSetting?> GetSettingsAsync()
        {
            var data = await _db.StringGetAsync(SettingsKey);
            if (data.IsNullOrEmpty) return null;

            var cacheDto = JsonSerializer.Deserialize<GlobalSettingsCacheDto>(data!, _jsonOptions);

            return cacheDto.Adapt<GlobalSetting>();
        }

        public async Task SetSettingsAsync(GlobalSetting settings)
        {
            try
            {
                // 1. Prepare the DTO
                var cacheDto = settings.Adapt<GlobalSettingsCacheDto>();
                var json = JsonSerializer.Serialize(cacheDto);

                // 2. Attempt the write
                await _db.StringSetAsync(SettingsKey, json, TimeSpan.FromDays(7));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis Set failed for {Key}. Invalidate initiated to prevent stale data.", SettingsKey);

                try
                {
                    await InvalidateAsync();
                }
                catch
                {
                }
            }
        }

        public async Task InvalidateAsync()
        {
            await _db.KeyDeleteAsync(SettingsKey);
        }
    }
}