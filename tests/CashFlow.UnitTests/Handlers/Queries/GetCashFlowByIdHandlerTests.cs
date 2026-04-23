using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Application.CashFlow.UseCases.Queries.GetCashFlowById;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;

namespace CashFlow.UnitTests.Handlers.Queries;

public sealed class GetCashFlowByIdHandlerTests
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

    [Fact]
    public async Task Handle_EntityNotFound_ReturnsNull()
    {
        await using var db = CreateDbContext();
        var cache = new Mock<ICacheProvider>();
        cache
            .Setup(c =>
                c.GetAsync<CashFlowResponse>(It.IsAny<string>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync((CashFlowResponse?)null);

        var handler = new GetCashFlowByIdHandler(db, cache.Object, DefaultCacheOptions());
        var request = new GetCashFlowByIdRequest(Guid.NewGuid());

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task Handle_CacheMiss_QueriesDbAndCachesResult()
    {
        await using var db = CreateDbContext();
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));
        db.CashFlows.Add(entity);
        await db.SaveChangesAsync();

        var cache = new Mock<ICacheProvider>();
        cache
            .Setup(c =>
                c.GetAsync<CashFlowResponse>(It.IsAny<string>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync((CashFlowResponse?)null);
        cache
            .Setup(c =>
                c.SetAsync(
                    It.IsAny<string>(),
                    It.IsAny<CashFlowResponse>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .Returns(Task.CompletedTask);

        var handler = new GetCashFlowByIdHandler(db, cache.Object, DefaultCacheOptions());
        var request = new GetCashFlowByIdRequest(entity.Id);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(entity.Id, result.Id);
        Assert.Equal(100m, result.Value);
        cache.Verify(
            c =>
                c.SetAsync(
                    It.Is<string>(k => k.Contains(entity.Id.ToString())),
                    It.IsAny<CashFlowResponse>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_CacheHit_ReturnsCachedValueWithoutHittingDb()
    {
        await using var db = CreateDbContext();
        var cachedResponse = new CashFlowResponse(
            Guid.NewGuid(),
            200m,
            EntryType.Expense,
            DateTime.UtcNow.AddHours(-1),
            -200m,
            DateTime.UtcNow,
            null,
            null
        );

        var cache = new Mock<ICacheProvider>();
        cache
            .Setup(c =>
                c.GetAsync<CashFlowResponse>(It.IsAny<string>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(cachedResponse);

        var handler = new GetCashFlowByIdHandler(db, cache.Object, DefaultCacheOptions());
        var request = new GetCashFlowByIdRequest(cachedResponse.Id);

        var result = await handler.Handle(request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(200m, result.Value);
        cache.Verify(
            c =>
                c.SetAsync(
                    It.IsAny<string>(),
                    It.IsAny<CashFlowResponse>(),
                    It.IsAny<TimeSpan?>(),
                    It.IsAny<CancellationToken>()
                ),
            Times.Never
        );
    }
}
