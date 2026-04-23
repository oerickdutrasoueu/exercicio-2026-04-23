using System.Security.Claims;

namespace CashFlow.Infrastructure.Extensions;

/// <summary>
/// Represents claim helper extensions.
/// </summary>
/// <remarks>This class provides helpers to extract values from claim collections.</remarks>
public static class ClaimsExtension
{
    /// <summary>
    /// Gets a claim value by type.
    /// </summary>
    /// <remarks>This method returns an empty string when the claim is missing.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <param name="claim">The claim type.</param>
    /// <returns>The claim value or an empty string.</returns>
    public static string GetValue(this IEnumerable<Claim> claims, string claim)
    {
        if (claims.Any(c => c.Type.Equals(claim)))
            return claims.FirstOrDefault(c => c.Type.Equals(claim))!.Value;

        return string.Empty;
    }

    /// <summary>
    /// Gets the username from claims.
    /// </summary>
    /// <remarks>This method checks preferred username claims.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <returns>The username or an empty string.</returns>
    public static string GetUsername(this IEnumerable<Claim> claims)
    {
        if (claims.Any(c => c.Type.Equals("preferred_username")))
            return claims.FirstOrDefault(c => c.Type.Equals("preferred_username"))!.Value;

        return string.Empty;
    }

    /// <summary>
    /// Gets the email address from claims.
    /// </summary>
    /// <remarks>This method checks email claims.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <returns>The email or an empty string.</returns>
    public static string GetEmail(this IEnumerable<Claim> claims)
    {
        if (claims.Any(c => c.Type.Equals("email")))
            return claims.FirstOrDefault(c => c.Type.Equals("email"))!.Value;

        return string.Empty;
    }

    /// <summary>
    /// Gets the last name from claims.
    /// </summary>
    /// <remarks>This method checks family name claims.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <returns>The last name or an empty string.</returns>
    public static string GetLastName(this IEnumerable<Claim> claims)
    {
        if (claims.Any(c => c.Type.Equals("family_name")))
            return claims.FirstOrDefault(c => c.Type.Equals("family_name"))!.Value;

        return string.Empty;
    }

    /// <summary>
    /// Gets the first name from claims.
    /// </summary>
    /// <remarks>This method checks given name claims.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <returns>The first name or an empty string.</returns>
    public static string GetFirstName(this IEnumerable<Claim> claims)
    {
        if (claims.Any(c => c.Type.Equals("given_name")))
            return claims.FirstOrDefault(c => c.Type.Equals("given_name"))!.Value;

        return string.Empty;
    }

    /// <summary>
    /// Gets the full name from claims.
    /// </summary>
    /// <remarks>This method checks name claims.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <returns>The full name or an empty string.</returns>
    public static string GetFullName(this IEnumerable<Claim> claims)
    {
        if (claims.Any(c => c.Type.Equals("name")))
            return claims.FirstOrDefault(c => c.Type.Equals("name"))!.Value;

        return string.Empty;
    }

    /// <summary>
    /// Gets the role from claims.
    /// </summary>
    /// <remarks>This method checks role claims.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <returns>The role or an empty string.</returns>
    public static string GetRole(this IEnumerable<Claim> claims)
    {
        if (claims.Any(c => c.Type.Equals("role")))
            return claims.FirstOrDefault(c => c.Type.Equals("role"))!.Value;

        return string.Empty;
    }

    /// <summary>
    /// Gets the user identifier from claims.
    /// </summary>
    /// <remarks>This method checks uid claims.</remarks>
    /// <param name="claims">The claim collection.</param>
    /// <returns>The user identifier or an empty string.</returns>
    public static string GetUId(this IEnumerable<Claim> claims)
    {
        if (claims.Any(c => c.Type.Equals("uid")))
            return claims.FirstOrDefault(c => c.Type.Equals("uid"))!.Value;

        return Environment.GetEnvironmentVariable("WORKER_USER_ID") ?? string.Empty;
    }
}
