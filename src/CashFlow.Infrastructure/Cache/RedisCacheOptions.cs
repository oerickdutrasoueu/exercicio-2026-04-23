namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents Redis cache options.
/// </summary>
public class RedisCacheOptions
{
    /// <summary>
    /// Gets or sets the Redis host name.
    /// </summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Redis port.
    /// </summary>
    public int Port { get; set; } = 6379;

    /// <summary>
    /// Gets or sets the optional Redis password.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// Gets or sets the Redis database number.
    /// </summary>
    public int Database { get; set; }

    /// <summary>
    /// Gets or sets the connect timeout in milliseconds.
    /// </summary>
    public int ConnectTimeoutMs { get; set; } = 5000;
}
