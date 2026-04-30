using CashFlow.Infrastructure.Abstractions;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Worker;

public class OutboxWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxWorker> _logger;

    public OutboxWorker(IServiceScopeFactory scopeFactory, ILogger<OutboxWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CashFlowDbContext>();
            var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

            var mensagens = await context
                .OutboxMessages.Where(x => !x.Processed)
                .OrderBy(x => x.CreatedAt)
                .Take(50)
                .AsTracking()
                .ToListAsync();

            foreach (var msg in mensagens)
            {
                try
                {
                    var headers = new Dictionary<string, object>
                    {
                        { "message-id", msg.Id.ToString("D") },
                        { "outbox-id", msg.Id.ToString("D") },
                    };

                    await bus.PublishAsync(msg.Type, msg.Payload, headers);
                    msg.Processed = true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to publish outbox message {OutboxId}", msg.Id);
                }
            }

            await context.SaveChangesAsync(stoppingToken);

            await Task.Delay(2000, stoppingToken);
        }
    }
}
