using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Application.CashFlow.UseCases.Queries.GetCashFlowSummary;
using CashFlow.Domain.Entities;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;

namespace CashFlow.UnitTests.Handlers.Queries;

public sealed class GetCashFlowSummaryHandlerTests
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
                c.GetAsync<CashFlowSummaryResponse>(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync((CashFlowSummaryResponse?)null);
        cache
            .Setup(c =>
                c.SetAsync(
                    It.IsAny<string>(),
                    It.IsAny<CashFlowSummaryResponse>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(Task.CompletedTask);
        return cache;
    }

    [Fact]
    public async Task Handle_NoRecords_ReturnsZeroSummary()
    {
        await using var db = CreateDbContext();
        var handler = new GetCashFlowSummaryHandler(db, NoOpCache().Object, DefaultCacheOptions());

        var result = await handler.Handle(
            new GetCashFlowSummaryRequest(null, null),
            CancellationToken.None
        );

        Assert.Equal(0m, result.TotalIncome);
        Assert.Equal(0m, result.TotalExpense);
        Assert.Equal(0m, result.Balance);
        Assert.Empty(result.DailyBalances);
    }

    [Fact]
    public async Task Handle_DailyConsolidations_CalculatesCorrectSummary()
    {
        await using var db = CreateDbContext();
        var currentDay = DailyConsolidation.Create(DateTime.UtcNow.AddDays(-1));
        currentDay.AddEntry(EntryType.Income, 1000m);
        currentDay.AddEntry(EntryType.Expense, 300m);

        var previousDay = DailyConsolidation.Create(DateTime.UtcNow.AddDays(-2));
        previousDay.AddEntry(EntryType.Income, 500m);

        db.DailyConsolidations.Add(currentDay);
        db.DailyConsolidations.Add(previousDay);
        await db.SaveChangesAsync();

        var handler = new GetCashFlowSummaryHandler(db, NoOpCache().Object, DefaultCacheOptions());

        var result = await handler.Handle(
            new GetCashFlowSummaryRequest(null, null),
            CancellationToken.None
        );

        Assert.Equal(1500m, result.TotalIncome);
        Assert.Equal(300m, result.TotalExpense);
        Assert.Equal(1200m, result.Balance);
        Assert.Equal(2, result.DailyBalances.Count);
    }

    [Fact]
    public async Task Handle_CacheHit_ReturnsCachedSummaryWithoutHittingDb()
    {
        await using var db = CreateDbContext();
        var cachedSummary = new CashFlowSummaryResponse(
            2000m,
            500m,
            1500m,
            [new DailyConsolidationResponse(DateTime.UtcNow.Date, 2000m, 500m, 1500m)]
        );

        var cache = new Mock<ICacheProvider>();
        cache
            .Setup(c =>
                c.GetAsync<CashFlowSummaryResponse>(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(cachedSummary);

        var handler = new GetCashFlowSummaryHandler(db, cache.Object, DefaultCacheOptions());

        var result = await handler.Handle(
            new GetCashFlowSummaryRequest(null, null),
            CancellationToken.None
        );

        Assert.Equal(2000m, result.TotalIncome);
        Assert.Equal(500m, result.TotalExpense);
        Assert.Equal(1500m, result.Balance);
        Assert.Single(result.DailyBalances);
        cache.Verify(
            c =>
                c.SetAsync(
                    It.IsAny<string>(),
                    It.IsAny<CashFlowSummaryResponse>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }
}
