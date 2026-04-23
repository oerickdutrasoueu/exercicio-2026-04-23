namespace CashFlow.Infrastructure.Abstractions;

/// <summary>
/// Represents access to information about the current authenticated user.
/// </summary>
/// <remarks>This interface exposes identity data extracted from the auth context.</remarks>
public interface ICurrentUserService
{
    /// <summary>
    /// Gets the current user identifier.
    /// </summary>
    /// <remarks>This value is extracted from the authentication context.</remarks>
    /// <returns>The user identifier.</returns>
    string GetUId();

    /// <summary>
    /// Gets the current user email address.
    /// </summary>
    /// <remarks>This value is extracted from the authentication context.</remarks>
    /// <returns>The user email address.</returns>
    string GetEmail();

    /// <summary>
    /// Gets the current user full name.
    /// </summary>
    /// <remarks>This value is composed from available name claims.</remarks>
    /// <returns>The full name of the user.</returns>
    string GetFullName();

    /// <summary>
    /// Gets the current user username.
    /// </summary>
    /// <remarks>This value is extracted from username-related claims.</remarks>
    /// <returns>The username.</returns>
    string GetUsername();

    /// <summary>
    /// Gets the current user first name.
    /// </summary>
    /// <remarks>This value is extracted from the given-name claim when available.</remarks>
    /// <returns>The first name.</returns>
    string GetFirstName();

    /// <summary>
    /// Gets the current user last name.
    /// </summary>
    /// <remarks>This value is extracted from the family-name claim when available.</remarks>
    /// <returns>The last name.</returns>
    string GetLastName();
}
