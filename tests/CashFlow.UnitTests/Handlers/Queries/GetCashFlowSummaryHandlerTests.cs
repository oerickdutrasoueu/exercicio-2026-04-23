using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Application.CashFlow.UseCases.Queries.GetCashFlowSummary;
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
    }

    [Fact]
    public async Task Handle_IncomeAndExpense_CalculatesCorrectSummary()
    {
        await using var db = CreateDbContext();
        db.CashFlows.Add(CashFlowEntity.RegisterIncome(1000m, DateTime.UtcNow.AddHours(-1)));
        db.CashFlows.Add(CashFlowEntity.RegisterIncome(500m, DateTime.UtcNow.AddHours(-2)));
        db.CashFlows.Add(CashFlowEntity.RegisterExpense(300m, DateTime.UtcNow.AddHours(-3)));
        await db.SaveChangesAsync();

        var handler = new GetCashFlowSummaryHandler(db, NoOpCache().Object, DefaultCacheOptions());

        var result = await handler.Handle(
            new GetCashFlowSummaryRequest(null, null),
            CancellationToken.None
        );

        Assert.Equal(1500m, result.TotalIncome);
        Assert.Equal(300m, result.TotalExpense);
        Assert.Equal(1200m, result.Balance);
    }

    [Fact]
    public async Task Handle_CacheHit_ReturnsCachedSummaryWithoutHittingDb()
    {
        await using var db = CreateDbContext();
        var cachedSummary = new CashFlowSummaryResponse(2000m, 500m, 1500m);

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
