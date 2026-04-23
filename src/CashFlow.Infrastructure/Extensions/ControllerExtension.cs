using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CashFlow.Infrastructure.Extensions;

/// <summary>
/// Represents MVC controller registration helpers.
/// </summary>
/// <remarks>This class configures controllers and JSON options.</remarks>
public static class ControllerExtension
{
    /// <summary>
    /// Adds controllers with default JSON configuration.
    /// </summary>
    /// <remarks>This method configures camelCase and ignores null values.</remarks>
    /// <param name="services">The service collection.</param>
    public static void AddControllersWithDefaultConfig(this IServiceCollection services)
    {
        services
            .AddControllers(options =>
                options.Filters.Add(new ProducesAttribute("application/json"))
            )
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = System
                    .Text
                    .Json
                    .Serialization
                    .JsonIgnoreCondition
                    .WhenWritingNull;

                options.JsonSerializerOptions.PropertyNamingPolicy = System
                    .Text
                    .Json
                    .JsonNamingPolicy
                    .CamelCase;

                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
    }
}
