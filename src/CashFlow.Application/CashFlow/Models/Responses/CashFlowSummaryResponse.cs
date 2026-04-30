namespace CashFlow.Application.CashFlow.Models.Responses;

public sealed record CashFlowSummaryResponse(
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Balance,
    IReadOnlyCollection<DailyConsolidationResponse> DailyBalances
);
