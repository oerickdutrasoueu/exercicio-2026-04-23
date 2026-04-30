using System.Text;
using System.Text.Json;
using CashFlow.Infrastructure.Abstractions;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

public class RabbitMqBus : IMessageBus, IDisposable
{
    private const string DeadLetterExchange = "cashflow.consolidation.dlx";

    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqBus(IConfiguration config)
    {
        var factory = new ConnectionFactory
        {
            HostName =
                config["RabbitMq:Host"]
                ?? throw new InvalidOperationException("RabbitMq:Host configuration is missing"),
            UserName =
                config["RabbitMq:User"]
                ?? throw new InvalidOperationException("RabbitMq:User configuration is missing"),
            Password =
                config["RabbitMq:Password"]
                ?? throw new InvalidOperationException(
                    "RabbitMq:Password configuration is missing"
                ),
            DispatchConsumersAsync = true,
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
    }

    public Task PublishAsync<T>(T message, IDictionary<string, object>? headers = null)
    {
        var json = JsonSerializer.Serialize(message);
        return PublishAsync(typeof(T).Name, json, headers);
    }

    public Task PublishAsync(
        string messageType,
        string payload,
        IDictionary<string, object>? headers = null
    )
    {
        var deadQueue = $"{messageType}.dead";
        var queueArguments = new Dictionary<string, object>
        {
            { "x-dead-letter-exchange", DeadLetterExchange },
            { "x-dead-letter-routing-key", deadQueue },
        };

        _channel.ExchangeDeclare(
            exchange: DeadLetterExchange,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false
        );

        _channel.QueueDeclare(
            queue: messageType,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: queueArguments
        );

        _channel.QueueDeclare(queue: deadQueue, durable: true, exclusive: false, autoDelete: false);

        _channel.QueueBind(queue: deadQueue, exchange: DeadLetterExchange, routingKey: deadQueue);

        var body = Encoding.UTF8.GetBytes(payload);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;

        properties.Headers = new Dictionary<string, object>
        {
            { "message-type", messageType },
            { "created-at", DateTime.UtcNow.ToString("o") },
        };

        if (headers is not null)
        {
            foreach (var header in headers)
            {
                properties.Headers[header.Key] = header.Value;
            }
        }

        _channel.BasicPublish(
            exchange: "",
            routingKey: messageType,
            basicProperties: properties,
            body: body
        );

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}
