using Microsoft.Extensions.Configuration;
using Serilog;

namespace CashFlow.Infrastructure.Extensions;

public static class LoggerExtension
{
    public static void ConfigureSerilog(this IConfiguration configuration)
    {
        var loggerConfiguration = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var tableName = configuration["Serilog:MySql:TableName"] ?? "__Logs";

        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            loggerConfiguration = loggerConfiguration.WriteTo.MySQL(connectionString, tableName);
        }

        Log.Logger = loggerConfiguration.CreateLogger();
    }
}
