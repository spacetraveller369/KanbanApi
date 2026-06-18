using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace KanbanApi.Data
{
    public class RedisCacheService
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<RedisCacheService> _logger;
        
        
        private static int _cacheHits = 0;
        private static int _cacheMisses = 0;

        public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var cachedData = await _cache.GetStringAsync(key);
            if (cachedData == null)
            {
                _cacheMisses++;
                _logger.LogInformation($"[Redis] MISS для ключа: {key}. Всего Hits: {_cacheHits}, Misses: {_cacheMisses}");
                return default;
            }

            _cacheHits++;
            _logger.LogInformation($"[Redis] HIT для ключа: {key}. Всего Hits: {_cacheHits}, Misses: {_cacheMisses}");
            return JsonSerializer.Deserialize<T>(cachedData);
        }

        public async Task SetAsync<T>(string key, T data, TimeSpan ttl)
        {
            var options = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl };
            var jsonData = JsonSerializer.Serialize(data);
            await _cache.SetStringAsync(key, jsonData, options);
        }

        public async Task RemoveAsync(string key)
        {
            await _cache.RemoveAsync(key);
            _logger.LogInformation($"[Redis] ИНВАЛИДАЦИЯ кэша для ключа: {key}");
        }

        public string GetMetrics()
        {
            return $"Cache Metrics -> Hits: {_cacheHits}, Misses: {_cacheMisses}";
        }
    }
}