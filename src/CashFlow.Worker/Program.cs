using CashFlow.Infrastructure.Data.Extensions;
using CashFlow.Infrastructure.Extensions;
using CashFlow.Worker;
using Microsoft.EntityFrameworkCore;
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
builder.Services.AddHostedService<OutboxWorker>();

var host = builder.Build();
host.Run();
