using CashFlow.Application.CashFlow.Models.Responses;
using MediatR;

namespace CashFlow.Application.CashFlow.Models.Requests;

public sealed record GetCashFlowSummaryRequest(DateTime? StartDate, DateTime? EndDate)
    : IRequest<CashFlowSummaryResponse>;
