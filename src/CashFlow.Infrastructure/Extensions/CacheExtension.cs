using CashFlow.Infrastructure.Abstractions;
using CashFlow.Infrastructure.Cache;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CashFlow.Infrastructure.Extensions;

/// <summary>
/// Represents cache service registration helpers.
/// </summary>
public static class CacheExtension
{
    /// <summary>
    /// Adds cache services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureSettings">The cache settings configuration.</param>
    /// <param name="configureSqlServer">The SQL Server options configuration.</param>
    /// <param name="configureMySql">The MySQL options configuration.</param>
    /// <param name="configureRedis">The Redis options configuration.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddCacheServices(
        this IServiceCollection services,
        Action<CacheSettings> configureSettings,
        Action<SqlServerCacheOptions>? configureSqlServer = null,
        Action<MySqlCacheOptions>? configureMySql = null,
        Action<RedisCacheOptions>? configureRedis = null
    )
    {
        if (configureSettings == null)
        {
            throw new ArgumentNullException(nameof(configureSettings));
        }

        var settings = new CacheSettings();
        configureSettings(settings);
        ValidateSettings(settings);
        services.AddSingleton<IOptions<CacheSettings>>(
            Microsoft.Extensions.Options.Options.Create(settings)
        );

        services.AddMemoryCache();
        switch (settings.Provider)
        {
            case CacheProviderType.Memory:
                services.AddSingleton<ICacheProvider, MemoryCacheProvider>();
                break;
            case CacheProviderType.Redis:
                if (configureRedis == null)
                {
                    throw new InvalidOperationException("Redis cache options are missing.");
                }

                var redisOptions = new RedisCacheOptions();
                configureRedis(redisOptions);
                ValidateRedisOptions(redisOptions);
                services.AddSingleton<IOptions<RedisCacheOptions>>(
                    Microsoft.Extensions.Options.Options.Create(redisOptions)
                );

                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = BuildRedisConfiguration(redisOptions);
                    options.InstanceName = settings.KeyPrefix;
                });
                services.AddSingleton<ICacheProvider, RedisCacheProvider>();
                break;
            case CacheProviderType.MySql:
                if (configureMySql == null)
                {
                    throw new InvalidOperationException("MySql cache options are missing.");
                }

                var mySqlOptions = new MySqlCacheOptions();
                configureMySql(mySqlOptions);
                ValidateMySqlOptions(mySqlOptions);
                services.AddSingleton<IOptions<MySqlCacheOptions>>(
                    Microsoft.Extensions.Options.Options.Create(mySqlOptions)
                );
                services.AddSingleton<ICacheProvider, MySqlCacheProvider>();
                break;
            case CacheProviderType.SqlServer:
                if (configureSqlServer == null)
                {
                    throw new InvalidOperationException("SqlServer cache options are missing.");
                }

                var sqlServerOptions = new SqlServerCacheOptions();
                configureSqlServer(sqlServerOptions);
                ValidateSqlServerOptions(sqlServerOptions);
                services.AddSingleton<IOptions<SqlServerCacheOptions>>(
                    Microsoft.Extensions.Options.Options.Create(sqlServerOptions)
                );
                services.AddSingleton<ICacheProvider, SqlServerCacheProvider>();
                break;
            default:
                throw new InvalidOperationException(
                    $"Unsupported cache provider: {settings.Provider}"
                );
        }

        return services;
    }

    private static void ValidateSettings(CacheSettings settings)
    {
        if (!Enum.IsDefined(typeof(CacheProviderType), settings.Provider))
        {
            throw new ArgumentException("Invalid cache provider.", nameof(settings.Provider));
        }
    }

    private static void ValidateSqlServerOptions(SqlServerCacheOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            throw new ArgumentException(
                "SqlServer ConnectionString is required.",
                nameof(options.ConnectionString)
            );
        }

        CacheKeyHelper.ValidateTableName(options.TableName);
    }

    private static void ValidateMySqlOptions(MySqlCacheOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            throw new ArgumentException(
                "MySql ConnectionString is required.",
                nameof(options.ConnectionString)
            );
        }

        if (options.CommandTimeoutSeconds < 0)
        {
            throw new ArgumentException(
                "MySql CommandTimeoutSeconds must be zero or greater.",
                nameof(options.CommandTimeoutSeconds)
            );
        }

        if (options.ConnectionTimeoutSeconds < 0)
        {
            throw new ArgumentException(
                "MySql ConnectionTimeoutSeconds must be zero or greater.",
                nameof(options.ConnectionTimeoutSeconds)
            );
        }

        if (options.RetryCount < 0)
        {
            throw new ArgumentException(
                "MySql RetryCount must be zero or greater.",
                nameof(options.RetryCount)
            );
        }

        if (options.RetryBaseDelayMs < 0)
        {
            throw new ArgumentException(
                "MySql RetryBaseDelayMs must be zero or greater.",
                nameof(options.RetryBaseDelayMs)
            );
        }

        if (options.CircuitBreakThreshold < 0)
        {
            throw new ArgumentException(
                "MySql CircuitBreakThreshold must be zero or greater.",
                nameof(options.CircuitBreakThreshold)
            );
        }

        if (options.CircuitBreakDurationSeconds < 0)
        {
            throw new ArgumentException(
                "MySql CircuitBreakDurationSeconds must be zero or greater.",
                nameof(options.CircuitBreakDurationSeconds)
            );
        }

        CacheKeyHelper.ValidateTableName(options.TableName);
    }

    private static void ValidateRedisOptions(RedisCacheOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Host))
        {
            throw new ArgumentException("Redis Host is required.", nameof(options.Host));
        }

        if (options.Port <= 0)
        {
            throw new ArgumentException(
                "Redis Port must be greater than zero.",
                nameof(options.Port)
            );
        }
    }

    private static string BuildRedisConfiguration(RedisCacheOptions options)
    {
        var builder = new System.Text.StringBuilder();
        builder.Append(options.Host);
        builder.Append(":");
        builder.Append(options.Port);
        builder.Append($",defaultDatabase={options.Database}");
        builder.Append($",connectTimeout={options.ConnectTimeoutMs}");

        if (!string.IsNullOrWhiteSpace(options.Password))
        {
            builder.Append($",password={options.Password}");
        }

        return builder.ToString();
    }
}
