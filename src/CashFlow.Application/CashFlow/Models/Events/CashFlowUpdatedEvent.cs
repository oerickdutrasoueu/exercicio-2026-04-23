using CashFlow.Domain.Enums;

namespace CashFlow.Application.CashFlow.Models.Events;

public sealed record CashFlowUpdatedEvent(
    Guid Id,
    decimal Value,
    EntryType Type,
    DateTime Date,
    decimal BalanceImpact,
    DateTime? UpdatedAt
);
