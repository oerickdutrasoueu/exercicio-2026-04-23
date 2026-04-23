using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Application.CashFlow.UseCases.Queries.GetCashFlows;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;

namespace CashFlow.UnitTests.Handlers.Queries;

public sealed class GetCashFlowsHandlerTests
{
    private static CashFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<CashFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new CashFlowDbContext(options);
    }

    private static IOptions<CashFlowQueryCacheSettings> DefaultCacheOptions() =>
        Options.Create(new CashFlowQueryCacheSettings { QueryTtlMinutes = 5 });

    private static Mock<ICacheProvider> NoOpCache()
    {
        var cache = new Mock<ICacheProvider>();
        cache
            .Setup(c =>
                c.GetAsync<PaginationResult<CashFlowResponse>>(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync((PaginationResult<CashFlowResponse>?)null);
        cache
            .Setup(c =>
                c.SetAsync(
                    It.IsAny<string>(),
                    It.IsAny<PaginationResult<CashFlowResponse>>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(Task.CompletedTask);
        return cache;
    }

    [Fact]
    public async Task Handle_NoRecords_ReturnsEmptyPaginationResult()
    {
        await using var db = CreateDbContext();
        var handler = new GetCashFlowsHandler(db, NoOpCache().Object, DefaultCacheOptions());
        var request = new GetCashFlowsRequest(null, null, null);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task Handle_WithRecords_ReturnsPagedItems()
    {
        await using var db = CreateDbContext();
        db.CashFlows.Add(CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1)));
        db.CashFlows.Add(CashFlowEntity.RegisterExpense(50m, DateTime.UtcNow.AddHours(-2)));
        await db.SaveChangesAsync();

        var handler = new GetCashFlowsHandler(db, NoOpCache().Object, DefaultCacheOptions());
        var request = new GetCashFlowsRequest(null, null, null, Page: 1, PageSize: 20);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task Handle_FilterByIncomeType_ReturnsOnlyIncomeEntries()
    {
        await using var db = CreateDbContext();
        db.CashFlows.Add(CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1)));
        db.CashFlows.Add(CashFlowEntity.RegisterExpense(50m, DateTime.UtcNow.AddHours(-2)));
        await db.SaveChangesAsync();

        var handler = new GetCashFlowsHandler(db, NoOpCache().Object, DefaultCacheOptions());
        var request = new GetCashFlowsRequest(null, null, EntryType.Income);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Single(result.Data);
        Assert.All(result.Data, r => Assert.Equal(EntryType.Income, r.Type));
    }

    [Fact]
    public async Task Handle_PaginationPageSize1_ReturnsOnlyOneItem()
    {
        await using var db = CreateDbContext();
        db.CashFlows.Add(CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1)));
        db.CashFlows.Add(CashFlowEntity.RegisterIncome(200m, DateTime.UtcNow.AddHours(-2)));
        await db.SaveChangesAsync();

        var handler = new GetCashFlowsHandler(db, NoOpCache().Object, DefaultCacheOptions());
        var request = new GetCashFlowsRequest(null, null, null, Page: 1, PageSize: 1);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Single(result.Data);
    }

    [Fact]
    public async Task Handle_CacheHit_ReturnsCachedResultWithoutHittingDb()
    {
        await using var db = CreateDbContext();
        var cachedResult = new PaginationResult<CashFlowResponse>(
            [
                new CashFlowResponse(
                    Guid.NewGuid(),
                    999m,
                    EntryType.Income,
                    DateTime.UtcNow,
                    999m,
                    DateTime.UtcNow,
                    null,
                    null
                ),
            ],
            PaginationResult<CashFlowResponse>.CreatePaginationMetadata(1, 20, 1)
        );

        var cache = new Mock<ICacheProvider>();
        cache
            .Setup(c =>
                c.GetAsync<PaginationResult<CashFlowResponse>>(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(cachedResult);

        var handler = new GetCashFlowsHandler(db, cache.Object, DefaultCacheOptions());
        var request = new GetCashFlowsRequest(null, null, null);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Single(result.Data);
        Assert.Equal(999m, result.Data.First().Value);
        cache.Verify(
            c =>
                c.SetAsync(
                    It.IsAny<string>(),
                    It.IsAny<PaginationResult<CashFlowResponse>>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }
}
