using CashFlow.Application.CashFlow.Models.Events;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.UseCases.Commands.DeleteCashFlow;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.UnitTests.Handlers.Commands;

public sealed class DeleteCashFlowHandlerTests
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
    public async Task Handle_EntityNotFound_ReturnsFalse()
    {
        await using var db = CreateDbContext();
        var handler = new DeleteCashFlowHandler(db);
        var request = new DeleteCashFlowRequest(Guid.NewGuid());

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task Handle_ExistingEntity_ReturnsTrue()
    {
        await using var db = CreateDbContext();
        var seeded = await SeedAsync(db);
        var handler = new DeleteCashFlowHandler(db);
        var request = new DeleteCashFlowRequest(seeded.Id);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task Handle_ExistingEntity_SoftDeletesSetsDeletedAt()
    {
        await using var db = CreateDbContext();
        var seeded = await SeedAsync(db);
        var handler = new DeleteCashFlowHandler(db);
        var request = new DeleteCashFlowRequest(seeded.Id);

        await handler.Handle(request, CancellationToken.None);

        var deleted = await db
            .CashFlows.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == seeded.Id);
        Assert.NotNull(deleted);
        Assert.NotNull(deleted.DeletedAt);
    }

    [Fact]
    public async Task Handle_DeletedEntityIsHiddenByGlobalFilter()
    {
        await using var db = CreateDbContext();
        var seeded = await SeedAsync(db);
        var handler = new DeleteCashFlowHandler(db);
        var request = new DeleteCashFlowRequest(seeded.Id);

        await handler.Handle(request, CancellationToken.None);

        var visible = await db.CashFlows.FirstOrDefaultAsync(x => x.Id == seeded.Id);
        Assert.Null(visible);
    }

    [Fact]
    public async Task Handle_AddsOutboxMessageWithCorrectType()
    {
        await using var db = CreateDbContext();
        var seeded = await SeedAsync(db);
        var handler = new DeleteCashFlowHandler(db);
        var request = new DeleteCashFlowRequest(seeded.Id);

        await handler.Handle(request, CancellationToken.None);

        var outbox = await db.OutboxMessages.FirstOrDefaultAsync();
        Assert.NotNull(outbox);
        Assert.Equal(nameof(CashFlowDeletedEvent), outbox.Type);
    }
}
