using System.Text.Json;
using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Domain.Entities;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Worker.Services;

public sealed class DailyConsolidationProjector
{
    private readonly CashFlowDbContext _dbContext;

    public DailyConsolidationProjector(CashFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task ProjectAsync(
        string messageType,
        string payload,
        CancellationToken cancellationToken
    )
    {
        switch (messageType)
        {
            case nameof(CashFlowCreatedEvent):
                await ApplyCreatedAsync(payload, cancellationToken);
                break;
            case nameof(CashFlowUpdatedEvent):
                await ApplyUpdatedAsync(payload, cancellationToken);
                break;
            case nameof(CashFlowDeletedEvent):
                await ApplyDeletedAsync(payload, cancellationToken);
                break;
            default:
                throw new InvalidOperationException(
                    $"Unsupported message type for consolidation: {messageType}"
                );
        }
    }

    private async Task ApplyCreatedAsync(string payload, CancellationToken cancellationToken)
    {
        var integrationEvent = Deserialize<CashFlowCreatedEvent>(payload);
        var consolidation = await GetOrCreateAsync(integrationEvent.Date, cancellationToken);
        consolidation.AddEntry(integrationEvent.Type, integrationEvent.Value);
    }

    private async Task ApplyUpdatedAsync(string payload, CancellationToken cancellationToken)
    {
        var integrationEvent = Deserialize<CashFlowUpdatedEvent>(payload);

        await RemoveEntryAsync(
            integrationEvent.PreviousDate,
            integrationEvent.PreviousType,
            integrationEvent.PreviousValue,
            cancellationToken
        );

        var consolidation = await GetOrCreateAsync(integrationEvent.Date, cancellationToken);
        consolidation.AddEntry(integrationEvent.Type, integrationEvent.Value);
    }

    private async Task ApplyDeletedAsync(string payload, CancellationToken cancellationToken)
    {
        var integrationEvent = Deserialize<CashFlowDeletedEvent>(payload);

        await RemoveEntryAsync(
            integrationEvent.Date,
            integrationEvent.Type,
            integrationEvent.Value,
            cancellationToken
        );
    }

    private async Task RemoveEntryAsync(
        DateTime date,
        EntryType type,
        decimal value,
        CancellationToken cancellationToken
    )
    {
        var normalizedDate = NormalizeDate(date);
        var consolidation = await _dbContext.DailyConsolidations.FirstOrDefaultAsync(
            x => x.Date == normalizedDate,
            cancellationToken
        );

        if (consolidation is null)
            return;

        consolidation.RemoveEntry(type, value);

        if (consolidation.IsEmpty())
        {
            _dbContext.DailyConsolidations.Remove(consolidation);
        }
    }

    private async Task<DailyConsolidation> GetOrCreateAsync(
        DateTime date,
        CancellationToken cancellationToken
    )
    {
        var normalizedDate = NormalizeDate(date);
        var consolidation = await _dbContext.DailyConsolidations.FirstOrDefaultAsync(
            x => x.Date == normalizedDate,
            cancellationToken
        );

        if (consolidation is not null)
            return consolidation;

        consolidation = DailyConsolidation.Create(normalizedDate);
        _dbContext.DailyConsolidations.Add(consolidation);
        return consolidation;
    }

    private static T Deserialize<T>(string payload)
    {
        return JsonSerializer.Deserialize<T>(payload)
            ?? throw new InvalidOperationException(
                $"Failed to deserialize integration event payload to {typeof(T).Name}."
            );
    }

    private static DateTime NormalizeDate(DateTime date)
    {
        var utcDate = date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Utc),
        };

        return DateTime.SpecifyKind(utcDate.Date, DateTimeKind.Utc);
    }
}
