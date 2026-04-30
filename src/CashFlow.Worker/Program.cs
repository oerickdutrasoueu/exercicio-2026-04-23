using CashFlow.Infrastructure.Data.Extensions;
using CashFlow.Infrastructure.Extensions;
using CashFlow.Worker;
using CashFlow.Worker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

// Allows service-specific overrides via env vars, e.g. CASHFLOW_WORKER_ConnectionStrings__DefaultConnection
builder.Configuration.AddEnvironmentVariables(prefix: "CASHFLOW_WORKER_");

builder.Configuration.ConfigureSerilog();
builder.Services.AddSerilog();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDatabase(connectionString);
builder.Services.AddMessageBus();
builder.Services.AddScoped<DailyConsolidationProjector>();
builder.Services.AddHostedService<OutboxWorker>();
builder.Services.AddHostedService<ConsolidationWorker>();
builder.Services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

var openTelemetryOtlpEndpoint = builder.Configuration["OpenTelemetry:Otlp:Endpoint"];
var openTelemetryConsoleExporterEnabled =
    builder.Configuration.GetValue<bool?>("OpenTelemetry:ConsoleExporter:Enabled") ?? false;

builder
    .Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("CashFlow.Worker"))
    .WithTracing(tracing =>
    {
        tracing.AddHttpClientInstrumentation().AddEntityFrameworkCoreInstrumentation();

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
        metrics.AddHttpClientInstrumentation().AddRuntimeInstrumentation();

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

var host = builder.Build();
host.Run();
