using CashFlow.Infrastructure.Abstractions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace CashFlow.Infrastructure.Cache;

/// <summary>
/// Represents a SQL Server cache provider.
/// </summary>
public class SqlServerCacheProvider : ICacheProvider
{
    private readonly SqlServerCacheOptions _options;
    private readonly CacheSettings _settings;
    private readonly SemaphoreSlim _ensureLock = new(1, 1);
    private bool _tableEnsured;

    public SqlServerCacheProvider(
        IOptions<SqlServerCacheOptions> options,
        IOptions<CacheSettings> settings
    )
    {
        _options = options.Value;
        _settings = settings.Value;
        CacheKeyHelper.ValidateTableName(_options.TableName);
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        await EnsureTableExistsAsync(cancellationToken);
        var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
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
        await EnsureTableExistsAsync(cancellationToken);
        var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
        var payload = CacheSerialization.Serialize(value);
        var finalTtl = ttl ?? _settings.DefaultTtl;
        var createdAt = DateTime.UtcNow;
        var expiration = finalTtl.HasValue ? createdAt.Add(finalTtl.Value) : (DateTime?)null;

        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText =
            $@"
UPDATE {_options.TableName}
SET CacheValue = @value,
    CreatedAt = @createdAt,
    Expiration = @expiration
WHERE CacheKey = @key;

IF @@ROWCOUNT = 0
BEGIN
    INSERT INTO {_options.TableName} (CacheKey, CacheValue, CreatedAt, Expiration)
    VALUES (@key, @value, @createdAt, @expiration);
END";
        command.Parameters.AddWithValue("@key", cacheKey);
        command.Parameters.AddWithValue("@value", payload);
        command.Parameters.AddWithValue("@createdAt", createdAt);
        command.Parameters.AddWithValue("@expiration", expiration ?? (object)DBNull.Value);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await EnsureTableExistsAsync(cancellationToken);
        var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = $"DELETE FROM {_options.TableName} WHERE CacheKey = @key";
        command.Parameters.AddWithValue("@key", cacheKey);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        await EnsureTableExistsAsync(cancellationToken);
        var cacheKey = CacheKeyHelper.BuildDbKey(key, _settings.KeyPrefix);
        await using var connection = new SqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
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

            await using var connection = new SqlConnection(_options.ConnectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText =
                $@"
IF NOT EXISTS (
    SELECT 1
    FROM sys.objects
    WHERE object_id = OBJECT_ID(N'{_options.TableName}')
      AND type IN (N'U')
)
BEGIN
    CREATE TABLE {_options.TableName} (
        CacheKey VARCHAR(50) PRIMARY KEY,
        CacheValue NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME NOT NULL,
        Expiration DATETIME NULL
    );
    CREATE INDEX IX_{_options.TableName}_Expiration ON {_options.TableName} (Expiration);
END";

            await command.ExecuteNonQueryAsync(cancellationToken);
            _tableEnsured = true;
        }
        finally
        {
            _ensureLock.Release();
        }
    }
}
