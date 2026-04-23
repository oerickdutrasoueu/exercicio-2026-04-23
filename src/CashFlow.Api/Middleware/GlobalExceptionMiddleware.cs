using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Api.Middleware;

/// <summary>
/// Handles unhandled exceptions globally and converts them to standardized API responses.
/// </summary>
/// <remarks>
/// Domain exceptions are mapped to HTTP 400 responses, while unexpected exceptions
/// are mapped to HTTP 500 responses using the shared result envelope.
/// </remarks>
/// <summary>
/// Middleware that captures unhandled exceptions and returns standardized responses.
/// </summary>
/// <remarks>
/// Uses RFC-compliant problem details responses and enriches them with correlation data.
/// </remarks>
public sealed class GlobalExceptionMiddleware
{
    /// <summary>
    /// The next request delegate in the pipeline.
    /// </summary>
    private readonly RequestDelegate _next;

    /// <summary>
    /// The logger used to record exception details.
    /// </summary>
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    /// <summary>
    /// The hosting environment used to control error detail exposure.
    /// </summary>
    private readonly IWebHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of the <see cref="GlobalExceptionMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next request delegate in the pipeline.</param>
    /// <param name="logger">The logger used to record exception details.</param>
    /// <param name="environment">The hosting environment.</param>
    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IWebHostEnvironment environment
    )
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    /// <summary>
    /// Executes the middleware.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Handles unhandled exceptions and writes a standardized response.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <param name="exception">The exception that was thrown.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.TraceIdentifier;
        var traceId = context.TraceIdentifier;

        _logger.LogError(
            exception,
            "Unhandled exception | Path:{Path} Method:{Method} CorrelationId:{CorrelationId} TraceId:{TraceId}",
            context.Request.Path,
            context.Request.Method,
            correlationId,
            traceId
        );

        if (exception is ValidationException validationException)
        {
            await HandleValidationExceptionAsync(context, validationException, correlationId);
            return;
        }

        var (statusCode, message) = exception switch
        {
            KeyNotFoundException => (HttpStatusCode.NotFound, "Resource not found."),
            FileNotFoundException => (HttpStatusCode.NotFound, "Resource not found."),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized access."),
            ArgumentException => (HttpStatusCode.BadRequest, "Invalid request."),
            FormatException => (HttpStatusCode.BadRequest, "Invalid format."),
            _ => (HttpStatusCode.InternalServerError, "An internal server error occurred."),
        };

        var detail = _environment.IsDevelopment() ? exception.ToString() : exception.Message;

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = message,
            Detail = detail,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{(int)statusCode}",
        };

        problemDetails.Extensions["traceId"] = traceId;
        problemDetails.Extensions["correlationId"] = correlationId;
        problemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;
        problemDetails.Extensions["path"] = context.Request.Path;
        problemDetails.Extensions["method"] = context.Request.Method;

        if (!_environment.IsProduction())
        {
            _logger.LogError("Exception: {Exception}", exception);
            _logger.LogError("StackTrace: {StackTrace}", exception.StackTrace);
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var errorResult = new
        {
            success = false,
            data = (object?)null,
            error = problemDetails,
        };

        await context.Response.WriteAsJsonAsync(errorResult);
    }

    /// <summary>
    /// Handles FluentValidation validation exceptions.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <param name="validationException">The validation exception to handle.</param>
    /// <param name="correlationId">The correlation identifier for the request.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private async Task HandleValidationExceptionAsync(
        HttpContext context,
        ValidationException validationException,
        string correlationId
    )
    {
        var traceId = context.TraceIdentifier;

        var errors = validationException
            .Errors.GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        _logger.LogWarning(
            "Validation error | Path:{Path} CorrelationId:{CorrelationId} Errors:{Errors}",
            context.Request.Path,
            correlationId,
            JsonSerializer.Serialize(errors)
        );

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation error",
            Detail = "One or more fields contain invalid values.",
            Instance = context.Request.Path,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        };

        problemDetails.Extensions["errors"] = errors;
        problemDetails.Extensions["traceId"] = traceId;
        problemDetails.Extensions["correlationId"] = correlationId;
        problemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;
        problemDetails.Extensions["path"] = context.Request.Path;
        problemDetails.Extensions["method"] = context.Request.Method;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = StatusCodes.Status400BadRequest;

        var errorResult = new
        {
            success = false,
            data = (object?)null,
            error = problemDetails,
        };

        await context.Response.WriteAsJsonAsync(errorResult);
    }
}
