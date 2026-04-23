using Asp.Versioning;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Application.CashFlow.Models.Responses;
using CashFlow.Domain.Enums;
using CashFlow.Infrastructure.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Api.Controllers;

/// <summary>
/// Exposes API endpoints to manage cash flow entries.
/// </summary>
/// <remarks>
/// This controller centralizes listing, filtering, summarizing, creating,
/// updating, and deleting cash flow records through MediatR use cases.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class CashFlowController : ApiControllerBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CashFlowController"/> class.
    /// </summary>
    /// <remarks>
    /// The controller delegates business operations to application handlers via MediatR.
    /// </remarks>
    /// <param name="mediator">Mediator used to dispatch requests and commands.</param>
    public CashFlowController(IMediator mediator)
        : base(mediator) { }

    /// <summary>
    /// Retrieves cash flow entries filtered by optional period and entry type.
    /// </summary>
    /// <remarks>
    /// When no filter is provided, entries are returned using default pagination values.
    /// </remarks>
    /// <param name="startDate">Initial date used to filter entries.</param>
    /// <param name="endDate">Final date used to filter entries.</param>
    /// <param name="type">Entry type filter (income or expense).</param>
    /// <param name="page">Page number for pagination. Default is 1.</param>
    /// <param name="pageSize">Page size for pagination. Default is 20.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A paginated collection of cash flow entries.</returns>
    [HttpGet]
    [ProducesResponseType(
        typeof(Result<PaginationResult<CashFlowResponse>>),
        StatusCodes.Status200OK
    )]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] EntryType? type,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetCashFlowsRequest(startDate, endDate, type, page, pageSize),
            cancellationToken
        );

        return Success(result);
    }

    /// <summary>
    /// Retrieves a cash flow entry by its identifier.
    /// </summary>
    /// <remarks>
    /// Returns HTTP 404 when the entry does not exist.
    /// </remarks>
    /// <param name="id">Unique identifier of the cash flow entry.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>The cash flow entry when found; otherwise, not found.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<CashFlowResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _mediator.Send(new GetCashFlowByIdRequest(id), cancellationToken);

        return item is null ? NotFoundResult<string>("Cash flow entry not found.") : Success(item);
    }

    /// <summary>
    /// Retrieves an aggregated summary for cash flow entries in an optional period.
    /// </summary>
    /// <remarks>
    /// The summary is calculated by the application layer and can be restricted by date range.
    /// </remarks>
    /// <param name="startDate">Initial date used to filter entries before aggregation.</param>
    /// <param name="endDate">Final date used to filter entries before aggregation.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>The aggregated cash flow summary.</returns>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(Result<CashFlowSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(
            new GetCashFlowSummaryRequest(startDate, endDate),
            cancellationToken
        );

        return Success(result);
    }

    /// <summary>
    /// Creates a new cash flow entry.
    /// </summary>
    /// <remarks>
    /// Returns HTTP 400 when business rules are violated during creation.
    /// </remarks>
    /// <param name="request">Payload containing the entry data to be created.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>The created cash flow entry wrapped in a standardized result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Result<CashFlowResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<string>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateCashFlowRequest request,
        CancellationToken cancellationToken
    )
    {
        var response = await _mediator.Send(request, cancellationToken);

        return Success(response);
    }

    /// <summary>
    /// Updates an existing cash flow entry.
    /// </summary>
    /// <remarks>
    /// Returns HTTP 404 when the target entry does not exist and HTTP 400 for domain validation errors.
    /// </remarks>
    /// <param name="id">Unique identifier of the cash flow entry to update.</param>
    /// <param name="request">Payload containing updated entry data.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>The updated cash flow entry when successful.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<CashFlowResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<string>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCashFlowRequest request,
        CancellationToken cancellationToken
    )
    {
        var response = await _mediator.Send(request, cancellationToken);

        if (response is null)
            return NotFoundResult<string>("Cash flow entry not found.");

        return Success(response);
    }

    /// <summary>
    /// Deletes a cash flow entry by its identifier.
    /// </summary>
    /// <remarks>
    /// Returns HTTP 404 when the entry does not exist and HTTP 200 with a standardized result when deletion succeeds.
    /// </remarks>
    /// <param name="id">Unique identifier of the cash flow entry to delete.</param>
    /// <param name="cancellationToken">Cancellation token for the request.</param>
    /// <returns>A standardized result indicating whether the deletion was successful.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteCashFlowRequest(id), cancellationToken);

        if (!deleted)
            return NotFoundResult<string>("Cash flow entry not found.");

        return Success(true);
    }
}
