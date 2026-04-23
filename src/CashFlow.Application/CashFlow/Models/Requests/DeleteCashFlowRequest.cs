using MediatR;

namespace CashFlow.Application.CashFlow.Models.Requests;

public sealed record DeleteCashFlowRequest(Guid Id) : IRequest<bool>;
