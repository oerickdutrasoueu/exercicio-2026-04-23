using CashFlow.Infrastructure.Abstractions;
using CashFlow.Infrastructure.Data.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CashFlow.Infrastructure.Data.Extensions;

public static class DatabaseExtension
{
    public static void AddDatabase(this IServiceCollection services, string connectionString)
    {
        // Avoids startup blocking caused by ServerVersion.AutoDetect opening a DB connection.
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

        services.AddDbContext<CashFlowDbContext>(options =>
            options.UseMySql(connectionString, serverVersion)
        );
        services.AddSingleton<IDatabaseInterceptor, AuditInterceptor>();
        services.AddSingleton<SlowQueryInterceptor>();
    }
}
