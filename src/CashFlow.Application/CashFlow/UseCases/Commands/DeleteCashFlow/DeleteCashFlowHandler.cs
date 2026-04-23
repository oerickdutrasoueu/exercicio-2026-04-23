using System.Text.Json;
using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Application.CashFlow.UseCases.Commands.DeleteCashFlow;

public sealed class DeleteCashFlowHandler : IRequestHandler<DeleteCashFlowRequest, bool>
{
    private readonly CashFlowDbContext _dbContext;

    public DeleteCashFlowHandler(CashFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(
        DeleteCashFlowRequest request,
        CancellationToken cancellationToken
    )
    {
        var entity = await _dbContext.CashFlows.FirstOrDefaultAsync(
            x => x.Id == request.Id,
            cancellationToken
        );

        if (entity is null)
            return false;

        entity.Delete();

        var integrationEvent = new CashFlowDeletedEvent(entity.Id, entity.DeletedAt);

        var outboxPayload = JsonSerializer.Serialize(integrationEvent);

        _dbContext.OutboxMessages.Add(
            new Domain.Entities.OutboxMessage
            {
                Type = nameof(CashFlowDeletedEvent),
                Payload = outboxPayload,
                Processed = false,
            }
        );

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
