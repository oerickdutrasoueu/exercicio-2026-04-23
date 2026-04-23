using CashFlow.Domain.Abstractions;

namespace CashFlow.Domain.Entities;

public class OutboxMessage : Entity
{
    public string Type { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public bool Processed { get; set; }
}
