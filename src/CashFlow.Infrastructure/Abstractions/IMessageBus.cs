namespace CashFlow.Infrastructure.Abstractions;

public interface IMessageBus
{
    Task PublishAsync<T>(T message, IDictionary<string, object>? headers = null);
    Task PublishAsync(
        string messageType,
        string payload,
        IDictionary<string, object>? headers = null
    );
}
