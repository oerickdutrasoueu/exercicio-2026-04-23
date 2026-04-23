using CashFlow.Domain.Enums;

namespace CashFlow.Application.CashFlow.Models.Responses;

public sealed record CashFlowResponse(
    Guid Id,
    decimal Value,
    EntryType Type,
    DateTime Date,
    decimal BalanceImpact,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? DeletedAt
);
