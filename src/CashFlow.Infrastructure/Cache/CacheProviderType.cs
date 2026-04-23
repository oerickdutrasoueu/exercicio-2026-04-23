namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents the supported cache providers.
/// </summary>
public enum CacheProviderType
{
    /// <summary>
    /// In-memory cache provider.
    /// </summary>
    Memory,

    /// <summary>
    /// Redis cache provider.
    /// </summary>
    Redis,

    /// <summary>
    /// MySQL cache provider.
    /// </summary>
    MySql,

    /// <summary>
    /// SQL Server cache provider.
    /// </summary>
    SqlServer,
}
