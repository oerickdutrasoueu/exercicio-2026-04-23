using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.UseCases.Commands.UpdateCashFlow;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.UnitTests.Handlers.Commands;

public sealed class UpdateCashFlowHandlerTests
{
    private static CashFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<CashFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new CashFlowDbContext(options);
    }

    private static async Task<CashFlowEntity> SeedAsync(CashFlowDbContext db)
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));
        db.CashFlows.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsNull()
    {
        await using var db = CreateDbContext();
        var handler = new UpdateCashFlowHandler(db);
        var request = new UpdateCashFlowRequest(
            Guid.NewGuid(),
            200m,
            EntryType.Expense,
            DateTime.UtcNow.AddHours(-2)
        );

        var response = await handler.Handle(request, CancellationToken.None);

        Assert.Null(response);
    }

    [Fact]
    public async Task Handle_ValidRequest_ReturnsUpdatedResponse()
    {
        await using var db = CreateDbContext();
        var seeded = await SeedAsync(db);
        var handler = new UpdateCashFlowHandler(db);
        var newDate = DateTime.UtcNow.AddHours(-2);
        var request = new UpdateCashFlowRequest(seeded.Id, 300m, EntryType.Expense, newDate);

        var response = await handler.Handle(request, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Equal(300m, response.Value);
        Assert.Equal(EntryType.Expense, response.Type);
        Assert.Equal(-300m, response.BalanceImpact);
    }

    [Fact]
    public async Task Handle_AddsOutboxMessageWithCorrectType()
    {
        await using var db = CreateDbContext();
        var seeded = await SeedAsync(db);
        var handler = new UpdateCashFlowHandler(db);
        var request = new UpdateCashFlowRequest(
            seeded.Id,
            150m,
            EntryType.Income,
            DateTime.UtcNow.AddHours(-1)
        );

        await handler.Handle(request, CancellationToken.None);

        var outbox = await db.OutboxMessages.FirstOrDefaultAsync();
        Assert.NotNull(outbox);
        Assert.Equal(nameof(CashFlowUpdatedEvent), outbox.Type);
    }
}
