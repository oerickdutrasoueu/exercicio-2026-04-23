using CashFlow.Domain.Enums;

namespace CashFlow.Application.CashFlow.Models.Events;

public sealed record CashFlowUpdatedEvent(
    Guid Id,
    decimal PreviousValue,
    EntryType PreviousType,
    DateTime PreviousDate,
    decimal PreviousBalanceImpact,
    decimal Value,
    EntryType Type,
    DateTime Date,
    decimal BalanceImpact,
    DateTime? UpdatedAt
);
