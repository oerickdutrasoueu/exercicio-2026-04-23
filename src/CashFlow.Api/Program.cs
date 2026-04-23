using CashFlow.Api.Middleware;
using CashFlow.Application;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Infrastructure.Cache;
using CashFlow.Infrastructure.Data.Extensions;
using CashFlow.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

app.MapControllers();

app.Run();
