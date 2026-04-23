using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Domain.Enums;
using MediatR;

namespace CashFlow.Application.CashFlow.Models.Requests;

public sealed record UpdateCashFlowRequest(Guid Id, decimal Value, EntryType Type, DateTime Date)
    : IRequest<CashFlowResponse?>;
