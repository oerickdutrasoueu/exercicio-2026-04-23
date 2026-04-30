namespace CashFlow.Application.CashFlow.Models.Responses;

public sealed record DailyConsolidationResponse(
    DateTime Date,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Balance
);
