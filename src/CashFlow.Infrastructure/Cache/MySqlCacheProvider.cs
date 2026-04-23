using CashFlow.Infrastructure.Abstractions;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Polly;

namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents a MySQL cache provider.
/// </summary>
public class MySqlCacheProvider : ICacheProvider
{
    private readonly MySqlCacheOptions _options;
    private readonly CacheSettings _settings;
    private readonly SemaphoreSlim _ensureLock = new(1, 1);
    private bool _tableEnsured;
    private readonly string _connectionString;
    private readonly AsyncPolicy _writePolicy;

    public MySqlCacheProvider(IOptions<MySqlCacheOptions> options, IOptions<CacheSettings> settings)
    {
        _options = options.Value;
        _settings = settings.Value;
        CacheKeyHelper.ValidateTableName(_options.TableName);
        _connectionString = BuildConnectionString(_options);
        _writePolicy = BuildWritePolicy(_options);
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        await EnsureTableExistsAsync(cancellationToken);
        var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        ApplyCommandTimeout(command);
        command.CommandText =
            $"SELECT CacheValue, Expiration FROM {_options.TableName} WHERE CacheKey = @key";
        command.Parameters.AddWithValue("@key", cacheKey);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return default;
        }

        var expiration = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);
        if (expiration.HasValue && expiration.Value <= DateTime.UtcNow)
        {
            await reader.DisposeAsync();
            await RemoveAsync(key, cancellationToken);
            return default;
        }

        var json = reader.GetString(0);
        return CacheSerialization.Deserialize<T>(json);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? ttl = null,
        CancellationToken cancellationToken = default
    )
    {
        await _writePolicy.ExecuteAsync(
            async ct =>
            {
                await EnsureTableExistsAsync(ct);
                var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
                var payload = CacheSerialization.Serialize(value);
                var finalTtl = ttl ?? _settings.DefaultTtl;
                var createdAt = DateTime.UtcNow;
                var expiration = finalTtl.HasValue
                    ? createdAt.Add(finalTtl.Value)
                    : (DateTime?)null;

                await using var connection = new MySqlConnection(_connectionString);
                await connection.OpenAsync(ct);

                await using var command = connection.CreateCommand();
                ApplyCommandTimeout(command);
                command.CommandText =
                    $@"
INSERT INTO {_options.TableName} (CacheKey, CacheValue, CreatedAt, Expiration)
VALUES (@key, @value, @createdAt, @expiration)
ON DUPLICATE KEY UPDATE
    CacheValue = VALUES(CacheValue),
    CreatedAt = VALUES(CreatedAt),
    Expiration = VALUES(Expiration);";
                command.Parameters.AddWithValue("@key", cacheKey);
                command.Parameters.AddWithValue("@value", payload);
                command.Parameters.AddWithValue("@createdAt", createdAt);
                command.Parameters.AddWithValue("@expiration", expiration ?? (object)DBNull.Value);

                await command.ExecuteNonQueryAsync(ct);
            },
            cancellationToken
        );
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await EnsureTableExistsAsync(cancellationToken);
        var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        ApplyCommandTimeout(command);
        command.CommandText = $"DELETE FROM {_options.TableName} WHERE CacheKey = @key";
        command.Parameters.AddWithValue("@key", cacheKey);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        await EnsureTableExistsAsync(cancellationToken);
        var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        ApplyCommandTimeout(command);
        command.CommandText = $"SELECT Expiration FROM {_options.TableName} WHERE CacheKey = @key";
        command.Parameters.AddWithValue("@key", cacheKey);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        if (result == null || result == DBNull.Value)
        {
            return result != null;
        }

        if (result is DateTime expiration && expiration <= DateTime.UtcNow)
        {
            await RemoveAsync(key, cancellationToken);
            return false;
        }

        return true;
    }

    private async Task EnsureTableExistsAsync(CancellationToken cancellationToken)
    {
        if (_tableEnsured)
        {
            return;
        }

        await _ensureLock.WaitAsync(cancellationToken);
        try
        {
            if (_tableEnsured)
            {
                return;
            }

            await using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            ApplyCommandTimeout(command);
            command.CommandText =
                $@"
CREATE TABLE IF NOT EXISTS {_options.TableName} (
    CacheKey VARCHAR(50) PRIMARY KEY,
    CacheValue LONGTEXT NOT NULL,
    CreatedAt DATETIME NOT NULL,
    Expiration DATETIME NULL,
    INDEX IX_{_options.TableName}_Expiration (Expiration)
);";

            await command.ExecuteNonQueryAsync(cancellationToken);
            _tableEnsured = true;
        }
        finally
        {
            _ensureLock.Release();
        }
    }

    private static string BuildConnectionString(MySqlCacheOptions options)
    {
        var builder = new MySqlConnectionStringBuilder(options.ConnectionString);
        if (options.ConnectionTimeoutSeconds > 0)
        {
            builder.ConnectionTimeout = (uint)options.ConnectionTimeoutSeconds;
        }

        if (options.CommandTimeoutSeconds > 0)
        {
            builder.DefaultCommandTimeout = (uint)options.CommandTimeoutSeconds;
        }

        return builder.ConnectionString;
    }

    private static AsyncPolicy BuildWritePolicy(MySqlCacheOptions options)
    {
        AsyncPolicy retryPolicy = Policy.NoOpAsync();
        if (options.RetryCount > 0 && options.RetryBaseDelayMs > 0)
        {
            retryPolicy = Policy
                .Handle<MySqlException>()
                .Or<IOException>()
                .WaitAndRetryAsync(
                    options.RetryCount,
                    attempt =>
                        TimeSpan.FromMilliseconds(
                            options.RetryBaseDelayMs * Math.Pow(2, attempt - 1)
                        )
                );
        }

        AsyncPolicy breakerPolicy = Policy.NoOpAsync();
        if (options.CircuitBreakThreshold > 0 && options.CircuitBreakDurationSeconds > 0)
        {
            breakerPolicy = Policy
                .Handle<MySqlException>()
                .Or<IOException>()
                .CircuitBreakerAsync(
                    options.CircuitBreakThreshold,
                    TimeSpan.FromSeconds(options.CircuitBreakDurationSeconds)
                );
        }

        return Policy.WrapAsync(retryPolicy, breakerPolicy);
    }

    private void ApplyCommandTimeout(MySqlCommand command)
    {
        if (_options.CommandTimeoutSeconds > 0)
        {
            command.CommandTimeout = _options.CommandTimeoutSeconds;
        }
    }
}
