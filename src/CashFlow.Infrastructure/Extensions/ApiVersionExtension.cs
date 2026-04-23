using Asp.Versioning;
using Microsoft.Extensions.DependencyInjection;

namespace CashFlow.Infrastructure.Extensions;

/// <summary>
/// Represents API versioning service registration helpers.
/// </summary>
/// <remarks>This class configures API versioning defaults.</remarks>
public static class ApiVersionExtension
{
    /// <summary>
    /// Adds API versioning with default configuration.
    /// </summary>
    /// <remarks>This method configures default versioning and API explorer.</remarks>
    /// <param name="services">The service collection.</param>
    public static void AddApiVersioningWithDefaultConfig(this IServiceCollection services)
    {
        services.AddApiVersioning();
        services
            .AddApiVersioning(options =>
            {
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
    }
}
