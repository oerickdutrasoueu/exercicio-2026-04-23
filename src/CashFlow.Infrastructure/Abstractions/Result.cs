using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Infrastructure.Abstractions;

/// <summary>
/// Represents the result of an operation, encapsulating success status, returned data, and error details.
/// </summary>
/// <remarks>This class provides a standardized way to handle operation results, allowing for clear
/// success and error handling. It ensures immutability and consistency through static factory methods for creating
/// instances. The result includes a success indicator, optional data for successful operations, and structured
/// error details following RFC 7807 for failures. This pattern simplifies API responses and promotes consistent
/// error propagation across application layers.</remarks>
/// <typeparam name="T">The type of the data returned in case of a successful operation.</typeparam>
public class Result<T>
{
    /// <summary>
    /// Gets a value indicating whether the operation was successful.
    /// </summary>
    /// <remarks>This property is set to <see langword="true"/> if the operation completed
    /// successfully; otherwise, it is <see langword="false"/>.</remarks>
    public bool Success { get; private set; }

    /// <summary>
    /// Gets the data associated with the result, or null if no data is available.
    /// </summary>
    /// <remarks>This property is read-only and is typically set internally to represent the outcome
    /// of an operation. The value may be null if the operation did not produce a result or if an error
    /// occurred.</remarks>
    public T? Data { get; private set; }

    /// <summary>
    /// Gets the details of the error that occurred during the operation, if any.
    /// </summary>
    /// <remarks>This property may contain additional information about the error, such as error codes
    /// or messages, which can be useful for debugging or logging purposes. It is null if no error has
    /// occurred.</remarks>
    public ProblemDetails? Error { get; private set; }

    /// <summary>
    /// Initializes a new instance of the Result class with the specified success status, result data, and error
    /// details.
    /// </summary>
    /// <remarks>Use this constructor to create a Result instance that represents either a successful
    /// or failed operation, optionally including result data or error information as appropriate.</remarks>
    /// <param name="success">A value indicating whether the operation was successful.</param>
    /// <param name="data">The result data of the operation if successful; otherwise, null.</param>
    /// <param name="error">The error details if the operation failed; otherwise, null.</param>
    private Result(bool success, T? data, ProblemDetails? error)
    {
        Success = success;
        Data = data;
        Error = error;
    }

    /// <summary>
    /// Creates a successful result that includes the specified data.
    /// </summary>
    /// <remarks>Use this method to return a successful operation outcome with its associated data.</remarks>
    /// <param name="data">The result data of the operation.</param>
    /// <returns>A <see cref="Result{T}"/> instance representing a successful operation.</returns>
    public static Result<T> Ok(T data)
    {
        return new Result<T>(true, data, null);
    }

    /// <summary>
    /// Creates a failed result that includes the specified problem details.
    /// </summary>
    /// <remarks>Use this method to return error information in a consistent format when an operation
    /// does not succeed. The returned result will indicate failure and include the supplied problem details for
    /// further context.</remarks>
    /// <param name="problemDetails">The details describing the problem that caused the failure. Cannot be null.</param>
    /// <returns>A <see cref="Result{T}"/> instance representing a failed operation, containing the provided problem details.</returns>
    public static Result<T> Fail(ProblemDetails problemDetails)
    {
        return new Result<T>(false, default, problemDetails);
    }

    /// <summary>
    /// Creates a failed result containing problem details for the specified HTTP status code and error information.
    /// </summary>
    /// <remarks>Use this method to generate standardized error responses in APIs, enabling clients to
    /// understand the nature and context of failures.</remarks>
    /// <param name="statusCode">The HTTP status code that identifies the type of error.</param>
    /// <param name="title">A short, human-readable summary of the error.</param>
    /// <param name="detail">A detailed description of the error condition.</param>
    /// <param name="instance">A URI reference that identifies the specific occurrence of the error.</param>
    /// <returns>A <see cref="Result{T}"/> representing a failure, populated with the provided problem details.</returns>
    public static Result<T> Fail(int statusCode, string title, string detail, string instance)
    {
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = instance,
        };
        return new Result<T>(false, default, problemDetails);
    }

    /// <summary>
    /// Converts the current result instance to an appropriate IActionResult based on the operation's success or
    /// failure.
    /// </summary>
    /// <remarks>If the operation failed, the response status code is set to the value of Error.Status
    /// if available; otherwise, it defaults to 500 (Internal Server Error). This method is typically used to
    /// standardize API responses in controller actions.</remarks>
    /// <returns>An IActionResult that is 200 OK with the current instance as the response body if the operation was
    /// successful; otherwise, an ObjectResult with the current instance and an error status code.</returns>
    public IActionResult ToActionResult()
    {
        if (Success)
        {
            return new OkObjectResult(this);
        }

        return new ObjectResult(this) { StatusCode = Error?.Status ?? 500 };
    }
}
