using CashFlow.Infrastructure.Abstractions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents an in-memory cache provider.
/// </summary>
public class MemoryCacheProvider : ICacheProvider
{
    private readonly IMemoryCache _memoryCache;
    private readonly CacheSettings _settings;

    public MemoryCacheProvider(IMemoryCache memoryCache, IOptions<CacheSettings> settings)
    {
        _memoryCache = memoryCache;
        _settings = settings.Value;
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        if (_memoryCache.TryGetValue(cacheKey, out var value) && value is string json)
        {
            return Task.FromResult(CacheSerialization.Deserialize<T>(json));
        }

        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? ttl = null,
        CancellationToken cancellationToken = default
    )
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        var payload = CacheSerialization.Serialize(value);
        var finalTtl = ttl ?? _settings.DefaultTtl;
        var options = new MemoryCacheEntryOptions();
        if (finalTtl.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = finalTtl;
        }

        _memoryCache.Set(cacheKey, payload, options);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        _memoryCache.Remove(cacheKey);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        var cacheKey = CacheKeyHelper.ApplyPrefix(key, _settings.KeyPrefix);
        return Task.FromResult(_memoryCache.TryGetValue(cacheKey, out _));
    }
}
