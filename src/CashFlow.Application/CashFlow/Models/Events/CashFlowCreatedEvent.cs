using CashFlow.Domain.Enums;

namespace CashFlow.Application.CashFlow.Models.Events;

public sealed record CashFlowCreatedEvent(
    Guid Id,
    decimal Value,
    EntryType Type,
    DateTime Date,
    decimal BalanceImpact,
    DateTime CreatedAt
);
