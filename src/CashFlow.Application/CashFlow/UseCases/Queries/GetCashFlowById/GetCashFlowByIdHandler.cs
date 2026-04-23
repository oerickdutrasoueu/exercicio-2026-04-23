using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Infrastructure.Abstractions;
using CashFlow.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CashFlow.Application.CashFlow.UseCases.Queries.GetCashFlowById;

public sealed class GetCashFlowByIdHandler
    : IRequestHandler<GetCashFlowByIdRequest, CashFlowResponse?>
{
    private readonly CashFlowDbContext _dbContext;
    private readonly ICacheProvider _cacheProvider;
    private readonly CashFlowQueryCacheSettings _cacheSettings;

    public GetCashFlowByIdHandler(
        CashFlowDbContext dbContext,
        ICacheProvider cacheProvider,
        IOptions<CashFlowQueryCacheSettings> cacheSettings
    )
    {
        _dbContext = dbContext;
        _cacheProvider = cacheProvider;
        _cacheSettings = cacheSettings.Value;
    }

    public async Task<CashFlowResponse?> Handle(
        GetCashFlowByIdRequest request,
        CancellationToken cancellationToken
    )
    {
        var cacheKey = $"cashflow:query:by-id:{request.Id}";
        var cachedResponse = await _cacheProvider.GetAsync<CashFlowResponse>(
            cacheKey,
            cancellationToken
        );
        if (cachedResponse is not null)
        {
            return cachedResponse;
        }

        var response = await _dbContext
            .CashFlows.AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new CashFlowResponse(
                x.Id,
                x.Value,
                x.Type,
                x.Date,
                x.BalanceImpact,
                x.CreatedAt,
                x.UpdatedAt,
                x.DeletedAt
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is not null)
        {
            var ttl = TimeSpan.FromMinutes(Math.Max(1, _cacheSettings.QueryTtlMinutes));
            await _cacheProvider.SetAsync(cacheKey, response, ttl, cancellationToken);
        }

        return response;
    }
}
