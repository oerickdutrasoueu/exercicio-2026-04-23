using System.Text;
using CashFlow.Infrastructure.Abstractions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents a Redis cache provider.
/// </summary>
public class RedisCacheProvider : ICacheProvider
{
    private readonly IDistributedCache _cache;
    private readonly CacheSettings _settings;

    public RedisCacheProvider(IDistributedCache cache, IOptions<CacheSettings> settings)
    {
        _cache = cache;
        _settings = settings.Value;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        var payload = await _cache.GetAsync(cacheKey, cancellationToken);
        if (payload == null || payload.Length == 0)
        {
            return default;
        }

        var json = Encoding.UTF8.GetString(payload);
        return CacheSerialization.Deserialize<T>(json);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? ttl = null,
        CancellationToken cancellationToken = default
    )
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        var payload = Encoding.UTF8.GetBytes(CacheSerialization.Serialize(value));
        var finalTtl = ttl ?? _settings.DefaultTtl;
        var options = new DistributedCacheEntryOptions();
        if (finalTtl.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = finalTtl;
        }

        await _cache.SetAsync(cacheKey, payload, options, cancellationToken);
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        return _cache.RemoveAsync(cacheKey, cancellationToken);
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        var payload = await _cache.GetAsync(cacheKey, cancellationToken);
        return payload != null && payload.Length > 0;
    }
}
