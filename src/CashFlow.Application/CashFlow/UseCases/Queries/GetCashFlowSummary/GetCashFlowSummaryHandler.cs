using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Abstractions;
using CashFlow.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CashFlow.Application.CashFlow.UseCases.Queries.GetCashFlowSummary;

public sealed class GetCashFlowSummaryHandler
    : IRequestHandler<GetCashFlowSummaryRequest, CashFlowSummaryResponse>
{
    private readonly CashFlowDbContext _dbContext;
    private readonly ICacheProvider _cacheProvider;
    private readonly CashFlowQueryCacheSettings _cacheSettings;

    public GetCashFlowSummaryHandler(
        CashFlowDbContext dbContext,
        ICacheProvider cacheProvider,
        IOptions<CashFlowQueryCacheSettings> cacheSettings
    )
    {
        _dbContext = dbContext;
        _cacheProvider = cacheProvider;
        _cacheSettings = cacheSettings.Value;
    }

    public async Task<CashFlowSummaryResponse> Handle(
        GetCashFlowSummaryRequest request,
        CancellationToken cancellationToken
    )
    {
        var start = request.StartDate?.ToString("O") ?? "null";
        var end = request.EndDate?.ToString("O") ?? "null";
        var cacheKey = $"cashflow:query:summary:{start}:{end}";

        var cachedResponse = await _cacheProvider.GetAsync<CashFlowSummaryResponse>(
            cacheKey,
            cancellationToken
        );
        if (cachedResponse is not null)
        {
            return cachedResponse;
        }

        var query = _dbContext.DailyConsolidations.AsNoTracking();

        if (request.StartDate.HasValue)
            query = query.Where(x => x.Date >= request.StartDate.Value.Date);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.Date <= request.EndDate.Value.Date);

        var entries = await query.OrderBy(x => x.Date).ToListAsync(cancellationToken);

        var income = entries.Sum(x => x.TotalIncome);
        var expense = entries.Sum(x => x.TotalExpense);

        var dailyBalances = entries
            .Select(x => new DailyConsolidationResponse(
                x.Date,
                x.TotalIncome,
                x.TotalExpense,
                x.Balance
            ))
            .ToArray();

        var response = new CashFlowSummaryResponse(
            income,
            expense,
            income - expense,
            dailyBalances
        );
        var ttl = TimeSpan.FromMinutes(Math.Max(1, _cacheSettings.QueryTtlMinutes));
        await _cacheProvider.SetAsync(cacheKey, response, ttl, cancellationToken);

        return response;
    }
}
