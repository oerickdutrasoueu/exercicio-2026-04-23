using System.Text;
using System.Text.Json;
using CashFlow.Infrastructure.Abstractions;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

public class RabbitMqBus : IMessageBus, IDisposable
{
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

    public Task PublishAsync<T>(T message)
    {
        var json = JsonSerializer.Serialize(message);
        return PublishAsync(typeof(T).Name, json);
    }

    public Task PublishAsync(string messageType, string payload)
    {
        _channel.QueueDeclare(
            queue: messageType,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        var body = Encoding.UTF8.GetBytes(payload);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;

        properties.Headers = new Dictionary<string, object>
        {
            { "message-type", messageType },
            { "created-at", DateTime.UtcNow.ToString("o") },
        };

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
