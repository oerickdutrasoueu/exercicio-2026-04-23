using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.UseCases.Commands.CreateCashFlow;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.UnitTests.Handlers.Commands;

public sealed class CreateCashFlowHandlerTests
{
    private static CashFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<CashFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new CashFlowDbContext(options);
    }

    [Fact]
    public async Task Handle_IncomeRequest_ReturnsCashFlowResponseWithIncomeType()
    {
        await using var db = CreateDbContext();
        var handler = new CreateCashFlowHandler(db);
        var request = new CreateCashFlowRequest(
            500m,
            EntryType.Income,
            DateTime.UtcNow.AddHours(-1)
        );

        var response = await handler.Handle(request, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal(500m, response.Value);
        Assert.Equal(EntryType.Income, response.Type);
        Assert.Equal(500m, response.BalanceImpact);
    }

    [Fact]
    public async Task Handle_ExpenseRequest_ReturnsCashFlowResponseWithNegativeBalanceImpact()
    {
        await using var db = CreateDbContext();
        var handler = new CreateCashFlowHandler(db);
        var request = new CreateCashFlowRequest(
            200m,
            EntryType.Expense,
            DateTime.UtcNow.AddHours(-1)
        );

        var response = await handler.Handle(request, CancellationToken.None);

        Assert.Equal(EntryType.Expense, response.Type);
        Assert.Equal(-200m, response.BalanceImpact);
    }

    [Fact]
    public async Task Handle_PersistsEntityInDatabase()
    {
        await using var db = CreateDbContext();
        var handler = new CreateCashFlowHandler(db);
        var request = new CreateCashFlowRequest(
            100m,
            EntryType.Income,
            DateTime.UtcNow.AddHours(-1)
        );

        var response = await handler.Handle(request, CancellationToken.None);

        var saved = await db
            .CashFlows.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == response.Id);
        Assert.NotNull(saved);
    }

    [Fact]
    public async Task Handle_AddsOutboxMessageWithCorrectType()
    {
        await using var db = CreateDbContext();
        var handler = new CreateCashFlowHandler(db);
        var request = new CreateCashFlowRequest(
            100m,
            EntryType.Income,
            DateTime.UtcNow.AddHours(-1)
        );

        await handler.Handle(request, CancellationToken.None);

        var outbox = await db.OutboxMessages.FirstOrDefaultAsync();
        Assert.NotNull(outbox);
        Assert.Equal(nameof(CashFlowCreatedEvent), outbox.Type);
        Assert.False(outbox.Processed);
    }
}
