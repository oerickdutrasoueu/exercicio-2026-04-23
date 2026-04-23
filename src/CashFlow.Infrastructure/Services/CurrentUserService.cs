using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CashFlow.Infrastructure.Abstractions;
using CashFlow.Infrastructure.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace CashFlow.Infrastructure.Services;

/// <summary>
/// Represents a service for accessing the current authenticated user.
/// </summary>
/// <remarks>This class extracts claims from the current JWT token.</remarks>
public class CurrentUserService : ICurrentUserService
{
    private readonly List<Claim> _claims = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="CurrentUserService"/> class.
    /// </summary>
    /// <remarks>This constructor extracts claims from the current request token.</remarks>
    /// <param name="httpContextAccessor">The HTTP context accessor.</param>
    /// <param name="logger">The logger for diagnostics.</param>
    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor,
        ILogger<CurrentUserService> logger
    )
    {
        if (httpContextAccessor.HttpContext?.Request?.Headers == null)
            return;

        if (_claims.Count > 0)
            return;

        string token = httpContextAccessor.HttpContext.Request.Headers.ExtractToken();

        if (string.IsNullOrWhiteSpace(token))
            return;

        var tokenHandler = new JwtSecurityTokenHandler().ReadJwtToken(token);

        _claims = tokenHandler.Claims.ToList();
    }

    /// <summary>
    /// Gets the current user identifier.
    /// </summary>
    /// <remarks>This value is extracted from the user claims.</remarks>
    /// <returns>The user identifier.</returns>
    public string GetUId()
    {
        return _claims.GetUId();
    }

    /// <summary>
    /// Gets the current user email address.
    /// </summary>
    /// <remarks>This value is extracted from the user claims.</remarks>
    /// <returns>The user email address.</returns>
    public string GetEmail()
    {
        return _claims.GetEmail();
    }

    /// <summary>
    /// Gets the current user full name.
    /// </summary>
    /// <remarks>This value is composed from available name claims.</remarks>
    /// <returns>The full name of the user.</returns>
    public string GetFullName()
    {
        return _claims.GetFullName();
    }

    /// <summary>
    /// Gets the current user username.
    /// </summary>
    /// <remarks>This value is extracted from username-related claims.</remarks>
    /// <returns>The username.</returns>
    public string GetUsername()
    {
        return _claims.GetUsername();
    }

    /// <summary>
    /// Gets the current user first name.
    /// </summary>
    /// <remarks>This value is extracted from the given-name claim when available.</remarks>
    /// <returns>The first name.</returns>
    public string GetFirstName()
    {
        return _claims.GetFirstName();
    }

    /// <summary>
    /// Gets the current user last name.
    /// </summary>
    /// <remarks>This value is extracted from the family-name claim when available.</remarks>
    /// <returns>The last name.</returns>
    public string GetLastName()
    {
        return _claims.GetLastName();
    }
}
