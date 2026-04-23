namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents MySQL cache options.
/// </summary>
public class MySqlCacheOptions
{
    /// <summary>
    /// Gets or sets the connection string.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the default command timeout, in seconds.
    /// </summary>
    public int CommandTimeoutSeconds { get; set; } = 600;

    /// <summary>
    /// Gets or sets the connection timeout, in seconds.
    /// </summary>
    public int ConnectionTimeoutSeconds { get; set; } = 600;

    /// <summary>
    /// Gets or sets the retry count for cache writes.
    /// </summary>
    public int RetryCount { get; set; } = 3;

    /// <summary>
    /// Gets or sets the base delay for retries, in milliseconds.
    /// </summary>
    public int RetryBaseDelayMs { get; set; } = 200;

    /// <summary>
    /// Gets or sets the number of consecutive failures before opening the circuit.
    /// </summary>
    public int CircuitBreakThreshold { get; set; } = 5;

    /// <summary>
    /// Gets or sets the circuit break duration, in seconds.
    /// </summary>
    public int CircuitBreakDurationSeconds { get; set; } = 30;

    /// <summary>
    /// Gets or sets the cache table name.
    /// </summary>
    public string TableName { get; set; } = "__CacheEntries";
}
