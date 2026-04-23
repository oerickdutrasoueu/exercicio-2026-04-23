namespace CashFlow.Infrastructure.Abstractions;

public interface IMessageBus
{
    Task PublishAsync<T>(T message);
    Task PublishAsync(string messageType, string payload);
}
