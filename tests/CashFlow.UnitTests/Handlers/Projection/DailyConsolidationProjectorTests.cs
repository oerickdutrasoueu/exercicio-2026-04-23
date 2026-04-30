using System.Text.Json;
using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Domain.Entities;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using CashFlow.Worker.Services;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.UnitTests.Handlers.Projection;

public sealed class DailyConsolidationProjectorTests
{
    private static CashFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<CashFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new CashFlowDbContext(options);
    }

    [Fact]
    public async Task ProjectAsync_CreatedEvent_CreatesDailyConsolidation()
    {
        await using var db = CreateDbContext();
        var projector = new DailyConsolidationProjector(db);
        var eventDate = DateTime.UtcNow.AddDays(-1);
        var payload = JsonSerializer.Serialize(
            new CashFlowCreatedEvent(
                Guid.NewGuid(),
                120m,
                EntryType.Income,
                eventDate,
                120m,
                DateTime.UtcNow
            )
        );

        await projector.ProjectAsync(nameof(CashFlowCreatedEvent), payload, CancellationToken.None);
        await db.SaveChangesAsync();

        var consolidation = await db.DailyConsolidations.FirstOrDefaultAsync();
        Assert.NotNull(consolidation);
        Assert.Equal(eventDate.Date, consolidation.Date.Date);
        Assert.Equal(120m, consolidation.TotalIncome);
    }

    [Fact]
    public async Task ProjectAsync_UpdatedEvent_MovesValueAcrossDays()
    {
        await using var db = CreateDbContext();
        var previousDate = DateTime.UtcNow.AddDays(-2);
        var currentDate = DateTime.UtcNow.AddDays(-1);

        var previous = DailyConsolidation.Create(previousDate);
        previous.AddEntry(EntryType.Income, 100m);
        db.DailyConsolidations.Add(previous);
        await db.SaveChangesAsync();

        var projector = new DailyConsolidationProjector(db);
        var payload = JsonSerializer.Serialize(
            new CashFlowUpdatedEvent(
                Guid.NewGuid(),
                100m,
                EntryType.Income,
                previousDate,
                100m,
                40m,
                EntryType.Expense,
                currentDate,
                -40m,
                DateTime.UtcNow
            )
        );

        await projector.ProjectAsync(nameof(CashFlowUpdatedEvent), payload, CancellationToken.None);
        await db.SaveChangesAsync();

        var consolidations = await db.DailyConsolidations.OrderBy(x => x.Date).ToListAsync();
        Assert.Single(consolidations);
        Assert.Equal(currentDate.Date, consolidations[0].Date.Date);
        Assert.Equal(40m, consolidations[0].TotalExpense);
    }

    [Fact]
    public async Task ProjectAsync_DeletedEvent_RemovesEmptyDailyConsolidation()
    {
        await using var db = CreateDbContext();
        var date = DateTime.UtcNow.AddDays(-1);
        var consolidation = DailyConsolidation.Create(date);
        consolidation.AddEntry(EntryType.Income, 75m);
        db.DailyConsolidations.Add(consolidation);
        await db.SaveChangesAsync();

        var projector = new DailyConsolidationProjector(db);
        var payload = JsonSerializer.Serialize(
            new CashFlowDeletedEvent(
                Guid.NewGuid(),
                75m,
                EntryType.Income,
                date,
                75m,
                DateTime.UtcNow
            )
        );

        await projector.ProjectAsync(nameof(CashFlowDeletedEvent), payload, CancellationToken.None);
        await db.SaveChangesAsync();

        Assert.Empty(await db.DailyConsolidations.ToListAsync());
    }

    [Fact]
    public async Task ProjectAsync_UnsupportedMessageType_ThrowsInvalidOperationException()
    {
        await using var db = CreateDbContext();
        var projector = new DailyConsolidationProjector(db);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            projector.ProjectAsync("UnknownEvent", "{}", CancellationToken.None)
        );

        Assert.Contains("Unsupported message type", exception.Message);
    }
}
