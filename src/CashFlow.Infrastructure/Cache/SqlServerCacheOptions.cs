namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents SQL Server cache options.
/// </summary>
public class SqlServerCacheOptions
{
    /// <summary>
    /// Gets or sets the connection string.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the cache table name.
    /// </summary>
    public string TableName { get; set; } = "__CacheEntries";
}
