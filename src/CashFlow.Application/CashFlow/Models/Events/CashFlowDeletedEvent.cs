namespace CashFlow.Application.CashFlow.Models.Events;

public sealed record CashFlowDeletedEvent(Guid Id, DateTime? DeletedAt);
