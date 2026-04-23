using CashFlow.Infrastructure.Abstractions;
using Microsoft.Extensions.DependencyInjection;

public static class MessageBusExtension
{
    public static void AddMessageBus(this IServiceCollection services)
    {
        services.AddSingleton<IMessageBus, RabbitMqBus>();
    }
}
