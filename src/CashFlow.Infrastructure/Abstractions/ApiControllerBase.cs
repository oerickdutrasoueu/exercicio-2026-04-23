using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Infrastructure.Abstractions;

/// <summary>
/// Provides a base controller with standardized API responses.
/// </summary>
/// <remarks>
/// This base class centralizes MediatR access and helpers for returning consistent
/// success and error responses across API controllers.
/// </remarks>
[ApiController]
[Authorize]
public abstract class ApiControllerBase(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Represents the mediator used to dispatch requests.
    /// </summary>
    /// <remarks>
    /// This mediator is provided by dependency injection and is used by derived
    /// controllers to send commands and queries.
    /// </remarks>
    protected readonly IMediator _mediator = mediator;

    /// <summary>
    /// Returns a successful response with data.
    /// </summary>
    /// <remarks>
    /// This method wraps the data in a successful <see cref="Result{T}"/> response.
    /// </remarks>
    /// <typeparam name="T">The data type.</typeparam>
    /// <param name="data">The response payload.</param>
    /// <returns>An HTTP 200 response containing the result.</returns>
    protected IActionResult Success<T>(T data)
    {
        return Ok(Result<T>.Ok(data));
    }

    /// <summary>
    /// Returns a not found response with the provided message.
    /// </summary>
    /// <remarks>
    /// This method builds a <see cref="ProblemDetails"/> payload for 404 responses.
    /// </remarks>
    /// <typeparam name="T">The expected result type.</typeparam>
    /// <param name="message">The error message.</param>
    /// <returns>An HTTP 404 response.</returns>
    protected IActionResult NotFoundResult<T>(string message)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Recurso não encontrado",
            Detail = message,
            Instance = HttpContext.Request.Path,
            Type = "https://httpstatuses.com/404",
        };

        return NotFound(Result<T>.Fail(problemDetails));
    }

    /// <summary>
    /// Returns a bad request response with the provided message.
    /// </summary>
    /// <remarks>
    /// This method builds a <see cref="ProblemDetails"/> payload for 400 responses.
    /// </remarks>
    /// <typeparam name="T">The expected result type.</typeparam>
    /// <param name="message">The error message.</param>
    /// <returns>An HTTP 400 response.</returns>
    protected IActionResult BadRequestResult<T>(string message)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Requisição inválida",
            Detail = message,
            Instance = HttpContext.Request.Path,
            Type = "https://httpstatuses.com/400",
        };

        return BadRequest(Result<T>.Fail(problemDetails));
    }

    /// <summary>
    /// Returns an unauthorized response with the provided message.
    /// </summary>
    /// <remarks>
    /// This method builds a <see cref="ProblemDetails"/> payload for 401 responses.
    /// </remarks>
    /// <typeparam name="T">The expected result type.</typeparam>
    /// <param name="message">The error message.</param>
    /// <returns>An HTTP 401 response.</returns>
    protected IActionResult UnauthorizedResult<T>(string message)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Não autorizado",
            Detail = message,
            Instance = HttpContext.Request.Path,
            Type = "https://httpstatuses.com/401",
        };

        var result = Result<T>.Fail(problemDetails);
        return Unauthorized(result);
    }

    /// <summary>
    /// Returns a forbidden response with the provided message.
    /// </summary>
    /// <remarks>
    /// This method builds a <see cref="ProblemDetails"/> payload for 403 responses.
    /// </remarks>
    /// <typeparam name="T">The expected result type.</typeparam>
    /// <param name="message">The error message.</param>
    /// <returns>An HTTP 403 response.</returns>
    protected IActionResult ForbiddenResult<T>(string message)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Acesso proibido",
            Detail = message,
            Instance = HttpContext.Request.Path,
            Type = "https://httpstatuses.com/403",
        };

        var result = Result<T>.Fail(problemDetails);
        return StatusCode(StatusCodes.Status403Forbidden, result);
    }

    /// <summary>
    /// Returns a server error response with the provided message.
    /// </summary>
    /// <remarks>
    /// This method builds a <see cref="ProblemDetails"/> payload for 500 responses.
    /// </remarks>
    /// <typeparam name="T">The expected result type.</typeparam>
    /// <param name="message">The error message.</param>
    /// <returns>An HTTP 500 response.</returns>
    protected IActionResult ServerErrorResult<T>(string message)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Erro interno do servidor",
            Detail = message,
            Instance = HttpContext.Request.Path,
            Type = "https://httpstatuses.com/500",
        };

        var result = Result<T>.Fail(problemDetails);
        return StatusCode(StatusCodes.Status500InternalServerError, result);
    }

    /// <summary>
    /// Returns the appropriate HTTP response for a standardized result.
    /// </summary>
    /// <remarks>
    /// This method maps result status codes to the corresponding response helpers.
    /// </remarks>
    /// <typeparam name="T">The result data type.</typeparam>
    /// <param name="result">The standardized result.</param>
    /// <returns>The HTTP response for the result.</returns>
    protected IActionResult GetActionResult<T>(Result<T> result)
    {
        if (result.Success)
        {
            return Ok(result);
        }
        switch (result?.Error?.Status)
        {
            case StatusCodes.Status400BadRequest:
                return BadRequestResult<string>(result?.Error?.Detail!);
            case StatusCodes.Status401Unauthorized:
                return UnauthorizedResult<string>(result?.Error?.Detail!);
            case StatusCodes.Status403Forbidden:
                return ForbiddenResult<string>(result?.Error?.Detail!);
            case StatusCodes.Status404NotFound:
                return NotFoundResult<string>(result?.Error?.Detail!);
            case StatusCodes.Status500InternalServerError:
                return ServerErrorResult<string>(result?.Error?.Detail!);
            default:
                return StatusCode(StatusCodes.Status500InternalServerError, result);
        }
    }
}
