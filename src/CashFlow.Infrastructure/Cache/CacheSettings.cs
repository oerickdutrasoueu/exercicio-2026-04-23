namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents shared cache settings.
/// </summary>
public class CacheSettings
{
    /// <summary>
    /// Gets or sets the provider type.
    /// </summary>
    public CacheProviderType Provider { get; set; } = CacheProviderType.Memory;

    /// <summary>
    /// Gets or sets the key prefix used by the cache.
    /// </summary>
    public string KeyPrefix { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the default time-to-live.
    /// </summary>
    public TimeSpan? DefaultTtl { get; set; }
}
