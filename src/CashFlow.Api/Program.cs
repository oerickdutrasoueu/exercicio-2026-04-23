using CashFlow.Api.Middleware;
using CashFlow.Application;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Infrastructure.Cache;
using CashFlow.Infrastructure.Data.Extensions;
using CashFlow.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Allows service-specific overrides via env vars, e.g. CASHFLOW_API_ConnectionStrings__DefaultConnection
builder.Configuration.AddEnvironmentVariables(prefix: "CASHFLOW_API_");

builder.Configuration.ConfigureSerilog();
builder.Host.UseSerilog();

builder.Services.AddControllersWithDefaultConfig();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AssemblyReference).Assembly)
);

var keycloakAuthority = builder.Configuration["Keycloak:Authority"];
var swaggerOAuthAuthority = builder.Configuration["Swagger:OAuthAuthority"];
var keycloakRequireHttpsMetadata =
    builder.Configuration.GetValue<bool?>("Keycloak:RequireHttpsMetadata") ?? false;

var validIssuers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

void TryAddIssuer(string? authority)
{
    if (string.IsNullOrWhiteSpace(authority))
        return;

    if (!Uri.TryCreate(authority, UriKind.Absolute, out var uri))
        return;

    validIssuers.Add(uri.ToString().TrimEnd('/'));
}

TryAddIssuer(keycloakAuthority);
TryAddIssuer(swaggerOAuthAuthority);

builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = keycloakAuthority;
        options.RequireHttpsMetadata = keycloakRequireHttpsMetadata;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = validIssuers.Count > 0,
            ValidIssuers = validIssuers,
        };
    });

builder.Services.AddAuthorization();

var rabbitHost = builder.Configuration["RabbitMq:Host"] ?? "localhost";
var rabbitUser = builder.Configuration["RabbitMq:User"] ?? "guest";
var rabbitPassword = builder.Configuration["RabbitMq:Password"] ?? "guest";
var rabbitConnectionString =
    $"amqp://{Uri.EscapeDataString(rabbitUser)}:{Uri.EscapeDataString(rabbitPassword)}@{rabbitHost}:5672";

var redisHost = builder.Configuration["Redis:Host"] ?? "localhost";
var redisPort = builder.Configuration.GetValue<int?>("Redis:Port") ?? 6379;
var redisPassword = builder.Configuration["Redis:Password"];
var redisConnectionString = string.IsNullOrWhiteSpace(redisPassword)
    ? $"{redisHost}:{redisPort},abortConnect=false"
    : $"{redisHost}:{redisPort},password={redisPassword},abortConnect=false";

builder
    .Services.AddHealthChecks()
    .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"])
    .AddMySql(
        connectionStringFactory: _ =>
            builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found."
            ),
        name: "mysql",
        tags: ["ready"]
    )
    .AddRabbitMQ(rabbitConnectionString: rabbitConnectionString, name: "rabbitmq", tags: ["ready"])
    .AddRedis(redisConnectionString, name: "redis", tags: ["ready"]);

var openTelemetryOtlpEndpoint = builder.Configuration["OpenTelemetry:Otlp:Endpoint"];
var openTelemetryConsoleExporterEnabled =
    builder.Configuration.GetValue<bool?>("OpenTelemetry:ConsoleExporter:Enabled") ?? false;

builder
    .Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("CashFlow.Api"))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation();

        if (!string.IsNullOrWhiteSpace(openTelemetryOtlpEndpoint))
        {
            tracing.AddOtlpExporter(options =>
                options.Endpoint = new Uri(openTelemetryOtlpEndpoint)
            );
        }

        if (openTelemetryConsoleExporterEnabled)
        {
            tracing.AddConsoleExporter();
        }
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddRuntimeInstrumentation()
            .AddPrometheusExporter();

        if (!string.IsNullOrWhiteSpace(openTelemetryOtlpEndpoint))
        {
            metrics.AddOtlpExporter(options =>
                options.Endpoint = new Uri(openTelemetryOtlpEndpoint)
            );
        }

        if (openTelemetryConsoleExporterEnabled)
        {
            metrics.AddConsoleExporter();
        }
    });

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDatabase(connectionString);
builder.Services.Configure<CashFlowQueryCacheSettings>(builder.Configuration.GetSection("Cache"));
builder.Services.AddCacheServices(
    configureSettings: options =>
    {
        options.Provider = CacheProviderType.Redis;
        options.KeyPrefix = builder.Configuration["Cache:KeyPrefix"] ?? "cashflow";

        var defaultTtlMinutes = builder.Configuration.GetValue<int?>("Cache:DefaultTtlMinutes");
        if (defaultTtlMinutes.HasValue && defaultTtlMinutes.Value > 0)
        {
            options.DefaultTtl = TimeSpan.FromMinutes(defaultTtlMinutes.Value);
        }
    },
    configureRedis: options =>
    {
        options.Host = builder.Configuration["Redis:Host"] ?? "localhost";
        options.Port = builder.Configuration.GetValue<int?>("Redis:Port") ?? 6379;
        options.Password = builder.Configuration["Redis:Password"];
        options.Database = builder.Configuration.GetValue<int?>("Redis:Database") ?? 0;
        options.ConnectTimeoutMs =
            builder.Configuration.GetValue<int?>("Redis:ConnectTimeoutMs") ?? 5000;
    }
);
builder.Services.AddMessageBus();
builder.Services.AddApiVersioningWithDefaultConfig();
builder.Services.AddSwaggerWithDefaultConfig(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseSwaggerWithDefaultConfig();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapHealthChecks(
    "/health/live",
    new HealthCheckOptions { Predicate = registration => registration.Tags.Contains("live") }
);
app.MapHealthChecks(
    "/health/ready",
    new HealthCheckOptions { Predicate = registration => registration.Tags.Contains("ready") }
);
app.MapPrometheusScrapingEndpoint("/metrics");

app.MapControllers();

app.Run();
