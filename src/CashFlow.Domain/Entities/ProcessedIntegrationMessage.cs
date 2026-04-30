namespace CashFlow.Domain.Entities;

public sealed class ProcessedIntegrationMessage
{
    public string MessageId { get; set; } = string.Empty;
    public string MessageType { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
}
