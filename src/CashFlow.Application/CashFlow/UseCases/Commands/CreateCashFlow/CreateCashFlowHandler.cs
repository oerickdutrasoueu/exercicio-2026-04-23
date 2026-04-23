using System.Text.Json;
using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using MediatR;

namespace CashFlow.Application.CashFlow.UseCases.Commands.CreateCashFlow;

public sealed class CreateCashFlowHandler : IRequestHandler<CreateCashFlowRequest, CashFlowResponse>
{
    private readonly CashFlowDbContext _dbContext;

    public CreateCashFlowHandler(CashFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CashFlowResponse> Handle(
        CreateCashFlowRequest request,
        CancellationToken cancellationToken
    )
    {
        var entity =
            request.Type == EntryType.Income
                ? Domain.Entities.CashFlow.RegisterIncome(request.Value, request.Date)
                : Domain.Entities.CashFlow.RegisterExpense(request.Value, request.Date);

        _dbContext.CashFlows.Add(entity);

        var integrationEvent = new CashFlowCreatedEvent(
            entity.Id,
            entity.Value,
            entity.Type,
            entity.Date,
            entity.BalanceImpact,
            entity.CreatedAt
        );

        var outboxPayload = JsonSerializer.Serialize(integrationEvent);

        _dbContext.OutboxMessages.Add(
            new Domain.Entities.OutboxMessage
            {
                Type = nameof(CashFlowCreatedEvent),
                Payload = outboxPayload,
                Processed = false,
            }
        );

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CashFlowResponse(
            entity.Id,
            entity.Value,
            entity.Type,
            entity.Date,
            entity.BalanceImpact,
            entity.CreatedAt,
            entity.UpdatedAt,
            entity.DeletedAt
        );
    }
}
