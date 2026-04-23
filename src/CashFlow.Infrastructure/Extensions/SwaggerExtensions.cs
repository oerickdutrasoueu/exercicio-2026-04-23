using System.Reflection;
using CashFlow.Infrastructure.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CashFlow.Infrastructure.Extensions;

/// <summary>
/// Provides extension methods to register and expose Swagger/OpenAPI with the project's default conventions.
/// </summary>
/// <remarks>
/// The default configuration includes XML comments discovery, JWT bearer authentication metadata,
/// operation defaults, and stable schema identifiers based on fully qualified type names.
/// </remarks>
public static class SwaggerExtensions
{
    /// <summary>
    /// Registers Swagger generation services using the application's default configuration.
    /// </summary>
    /// <remarks>
    /// This method wires the custom Swagger options configurator, attempts to include XML
    /// documentation files from known assemblies, configures JWT bearer security definitions,
    /// and enables custom schema IDs to avoid naming collisions.
    /// </remarks>
    /// <param name="services">The service collection where Swagger services will be registered.</param>
    public static void AddSwaggerWithDefaultConfig(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

        services.AddSwaggerGen(options =>
        {
            var candidateXmlFiles = new[]
            {
                $"{Assembly.GetEntryAssembly()?.GetName().Name}.xml",
                $"{Assembly.GetExecutingAssembly().GetName().Name}.xml",
                "CashFlow.Api.xml",
            }
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .Select(name => Path.Combine(AppContext.BaseDirectory, name!))
                .ToList();

            foreach (var xmlPath in candidateXmlFiles)
            {
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath, true);
                }
            }

            options.OperationFilter<SwaggerDefaultValues>();

            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Description =
                        @"JWT Authorization header with Bearer. Example: 'Authorization: Bearer {token}'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                }
            );

            options.AddSecurityRequirement(
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer",
                            },
                        },
                        Array.Empty<string>()
                    },
                }
            );

            var oauthAuthority =
                configuration["Swagger:OAuthAuthority"]
                ?? configuration["Keycloak:Authority"]
                ?? "http://localhost:8085/realms/cashflow";

            if (Uri.TryCreate(oauthAuthority, UriKind.Absolute, out var authorityUri))
            {
                var oauthScheme = new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "oauth2",
                    },
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        AuthorizationCode = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri(
                                $"{authorityUri}/protocol/openid-connect/auth"
                            ),
                            TokenUrl = new Uri($"{authorityUri}/protocol/openid-connect/token"),
                            Scopes = new Dictionary<string, string>
                            {
                                { "openid", "OpenID Connect scope" },
                                { "profile", "User profile scope" },
                                { "email", "User email scope" },
                            },
                        },
                    },
                };

                options.AddSecurityDefinition("oauth2", oauthScheme);
                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        { oauthScheme, new[] { "openid", "profile", "email" } },
                    }
                );
            }

            options.CustomSchemaIds(type => type.FullName);
        });
    }

    /// <summary>
    /// Enables Swagger middleware and Swagger UI endpoints using the application's default routes.
    /// </summary>
    /// <remarks>
    /// This method exposes the OpenAPI JSON at the configured Swagger route template and
    /// configures Swagger UI to serve the default V1 endpoint under the <c>swagger</c> route prefix.
    /// </remarks>
    /// <param name="app">The web application where Swagger middleware will be enabled.</param>
    public static void UseSwaggerWithDefaultConfig(this WebApplication app)
    {
        app.UseSwagger(options =>
        {
            options.RouteTemplate = "swagger/{documentName}/swagger.json";
        });

        app.UseSwaggerUI(options =>
        {
            options.ConfigObject = new Swashbuckle.AspNetCore.SwaggerUI.ConfigObject
            {
                Urls = new List<Swashbuckle.AspNetCore.SwaggerUI.UrlDescriptor>
                {
                    new() { Url = "/swagger/v1/swagger.json", Name = "CashFlow API V1" },
                },
            };

            options.SwaggerEndpoint("/swagger/v1/swagger.json", "CashFlow API V1");

            var swaggerClientId =
                app.Configuration["Swagger:OAuthClientId"]
                ?? app.Configuration["Keycloak:ClientId"]
                ?? "cashflow-swagger";

            options.OAuthClientId(swaggerClientId);
            options.OAuthUsePkce();
            options.OAuthScopeSeparator(" ");

            options.RoutePrefix = "swagger";
        });
    }
}
