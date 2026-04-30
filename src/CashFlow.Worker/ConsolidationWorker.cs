using System.Text;
using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Domain.Entities;
using CashFlow.Infrastructure.Data;
using CashFlow.Worker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CashFlow.Worker;

public sealed class ConsolidationWorker : BackgroundService, IDisposable
{
    private const string MessageIdHeader = "message-id";
    private const string DeadLetterExchange = "cashflow.consolidation.dlx";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ConsolidationWorker> _logger;
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string[] _eventQueues =
    [
        nameof(CashFlowCreatedEvent),
        nameof(CashFlowUpdatedEvent),
        nameof(CashFlowDeletedEvent),
    ];

    public ConsolidationWorker(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<ConsolidationWorker> logger
    )
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var factory = new ConnectionFactory
        {
            HostName =
                configuration["RabbitMq:Host"]
                ?? throw new InvalidOperationException("RabbitMq:Host configuration is missing"),
            UserName =
                configuration["RabbitMq:User"]
                ?? throw new InvalidOperationException("RabbitMq:User configuration is missing"),
            Password =
                configuration["RabbitMq:Password"]
                ?? throw new InvalidOperationException(
                    "RabbitMq:Password configuration is missing"
                ),
            DispatchConsumersAsync = true,
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.BasicQos(0, prefetchCount: 20, global: false);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel.ExchangeDeclare(
            exchange: DeadLetterExchange,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false
        );

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            var messageType = ea.RoutingKey;
            var payload = Encoding.UTF8.GetString(ea.Body.ToArray());

            try
            {
                var messageId = GetHeaderValue(ea.BasicProperties, MessageIdHeader);
                if (string.IsNullOrWhiteSpace(messageId))
                {
                    throw new NonRetryableMessageException(
                        $"Message header '{MessageIdHeader}' is required for idempotent projection."
                    );
                }

                using var scope = _scopeFactory.CreateScope();
                var projector =
                    scope.ServiceProvider.GetRequiredService<DailyConsolidationProjector>();
                var dbContext = scope.ServiceProvider.GetRequiredService<CashFlowDbContext>();

                var alreadyProcessed = await dbContext.ProcessedIntegrationMessages.AnyAsync(
                    x => x.MessageId == messageId,
                    stoppingToken
                );

                if (alreadyProcessed)
                {
                    _logger.LogInformation(
                        "Skipping already processed integration message {MessageId} ({MessageType})",
                        messageId,
                        messageType
                    );

                    _channel.BasicAck(ea.DeliveryTag, multiple: false);
                    return;
                }

                await projector.ProjectAsync(messageType, payload, stoppingToken);
                dbContext.ProcessedIntegrationMessages.Add(
                    new ProcessedIntegrationMessage
                    {
                        MessageId = messageId,
                        MessageType = messageType,
                        ProcessedAt = DateTime.UtcNow,
                    }
                );
                await dbContext.SaveChangesAsync(stoppingToken);

                _channel.BasicAck(ea.DeliveryTag, multiple: false);
            }
            catch (NonRetryableMessageException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Non-retryable message moved to dead-letter queue. Type:{MessageType}",
                    messageType
                );

                _channel.BasicReject(ea.DeliveryTag, requeue: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to project RabbitMQ message {MessageType} into daily consolidation read model",
                    messageType
                );

                var shouldRetry = !ea.Redelivered;
                _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: shouldRetry);
            }
        };

        foreach (var queue in _eventQueues)
        {
            var deadQueue = $"{queue}.dead";
            var queueArguments = new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", DeadLetterExchange },
                { "x-dead-letter-routing-key", deadQueue },
            };

            _channel.QueueDeclare(
                queue: queue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: queueArguments
            );

            _channel.QueueDeclare(
                queue: deadQueue,
                durable: true,
                exclusive: false,
                autoDelete: false
            );

            _channel.QueueBind(
                queue: deadQueue,
                exchange: DeadLetterExchange,
                routingKey: deadQueue
            );

            _channel.BasicConsume(queue: queue, autoAck: false, consumer: consumer);
        }

        _logger.LogInformation(
            "ConsolidationWorker is consuming events from RabbitMQ queues: {Queues}",
            string.Join(", ", _eventQueues)
        );

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (TaskCanceledException)
        {
            // Expected when host is shutting down.
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }

    private static string? GetHeaderValue(IBasicProperties? basicProperties, string key)
    {
        if (basicProperties?.Headers is null)
            return null;

        if (!basicProperties.Headers.TryGetValue(key, out var headerValue) || headerValue is null)
            return null;

        return headerValue switch
        {
            byte[] bytes => Encoding.UTF8.GetString(bytes),
            string value => value,
            _ => headerValue.ToString(),
        };
    }

    private sealed class NonRetryableMessageException : Exception
    {
        public NonRetryableMessageException(string message)
            : base(message) { }
    }
}
