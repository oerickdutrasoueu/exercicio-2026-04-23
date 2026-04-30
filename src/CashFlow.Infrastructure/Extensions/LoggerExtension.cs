using Microsoft.Extensions.Configuration;
using Serilog;

namespace CashFlow.Infrastructure.Extensions;

public static class LoggerExtension
{
    public static void ConfigureSerilog(this IConfiguration configuration)
    {
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger();
    }
}
