using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Domain.Enums;
using MediatR;

namespace CashFlow.Application.CashFlow.Models.Requests;

public sealed record CreateCashFlowRequest(decimal Value, EntryType Type, DateTime Date)
    : IRequest<CashFlowResponse>;
