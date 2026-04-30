using System.Text.Json;
using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Application.CashFlow.UseCases.Commands.UpdateCashFlow;

public sealed class UpdateCashFlowHandler
    : IRequestHandler<UpdateCashFlowRequest, CashFlowResponse?>
{
    private readonly CashFlowDbContext _dbContext;

    public UpdateCashFlowHandler(CashFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CashFlowResponse?> Handle(
        UpdateCashFlowRequest request,
        CancellationToken cancellationToken
    )
    {
        var entity = await _dbContext.CashFlows.FirstOrDefaultAsync(
            x => x.Id == request.Id,
            cancellationToken
        );

        if (entity is null)
            return null;

        var previousValue = entity.Value;
        var previousType = entity.Type;
        var previousDate = entity.Date;
        var previousBalanceImpact = entity.BalanceImpact;

        entity.ChangeAmount(request.Value);
        entity.ChangeType(request.Type);
        entity.ChangeDate(request.Date);

        var integrationEvent = new CashFlowUpdatedEvent(
            entity.Id,
            previousValue,
            previousType,
            previousDate,
            previousBalanceImpact,
            entity.Value,
            entity.Type,
            entity.Date,
            entity.BalanceImpact,
            entity.UpdatedAt
        );

        var outboxPayload = JsonSerializer.Serialize(integrationEvent);

        _dbContext.OutboxMessages.Add(
            new Domain.Entities.OutboxMessage
            {
                Type = nameof(CashFlowUpdatedEvent),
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
