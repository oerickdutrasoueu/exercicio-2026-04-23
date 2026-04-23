using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Abstractions;
using MediatR;

namespace CashFlow.Application.CashFlow.Models.Requests;

public sealed record GetCashFlowsRequest(
    DateTime? StartDate,
    DateTime? EndDate,
    EntryType? Type,
    int Page = 1,
    int PageSize = 20
) : IRequest<PaginationResult<CashFlowResponse>>;
