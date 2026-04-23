using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Application.CashFlow.Models.Settings;
using CashFlow.Infrastructure.Abstractions;
using CashFlow.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CashFlow.Application.CashFlow.UseCases.Queries.GetCashFlows;

public sealed class GetCashFlowsHandler
    : IRequestHandler<GetCashFlowsRequest, PaginationResult<CashFlowResponse>>
{
    private readonly CashFlowDbContext _dbContext;
    private readonly ICacheProvider _cacheProvider;
    private readonly CashFlowQueryCacheSettings _cacheSettings;

    public GetCashFlowsHandler(
        CashFlowDbContext dbContext,
        ICacheProvider cacheProvider,
        IOptions<CashFlowQueryCacheSettings> cacheSettings
    )
    {
        _dbContext = dbContext;
        _cacheProvider = cacheProvider;
        _cacheSettings = cacheSettings.Value;
    }

    public async Task<PaginationResult<CashFlowResponse>> Handle(
        GetCashFlowsRequest request,
        CancellationToken cancellationToken
    )
    {
        var start = request.StartDate?.ToString("O") ?? "null";
        var end = request.EndDate?.ToString("O") ?? "null";
        var type = request.Type?.ToString() ?? "null";
        var cacheKey =
            $"cashflow:query:list:{start}:{end}:{type}:page:{request.Page}:size:{request.PageSize}";

        var cachedResponse = await _cacheProvider.GetAsync<PaginationResult<CashFlowResponse>>(
            cacheKey,
            cancellationToken
        );
        if (cachedResponse is not null)
        {
            return cachedResponse;
        }

        var pagination = new PaginationBase { Page = request.Page, PageSize = request.PageSize };

        var query = _dbContext.CashFlows.AsNoTracking();

        if (request.StartDate.HasValue)
            query = query.Where(x => x.Date >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.Date <= request.EndDate.Value);

        if (request.Type.HasValue)
            query = query.Where(x => x.Type == request.Type.Value);

        var totalItems = await query.LongCountAsync(cancellationToken);

        if (totalItems == 0)
            return PaginationResult<CashFlowResponse>.CreateEmptyResult(
                pagination.Page,
                pagination.PageSize
            );

        var items = await query
            .OrderByDescending(x => x.Date)
            .Skip((int)pagination.Offset)
            .Take((int)pagination.PageSize)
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
            .ToListAsync(cancellationToken);

        var metadata = PaginationResult<CashFlowResponse>.CreatePaginationMetadata(
            pagination.Page,
            pagination.PageSize,
            totalItems
        );

        var response = new PaginationResult<CashFlowResponse>(items, metadata);
        var ttl = TimeSpan.FromMinutes(Math.Max(1, _cacheSettings.QueryTtlMinutes));
        await _cacheProvider.SetAsync(cacheKey, response, ttl, cancellationToken);

        return response;
    }
}
