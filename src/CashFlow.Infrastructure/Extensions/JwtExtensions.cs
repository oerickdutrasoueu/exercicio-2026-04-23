using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace CashFlow.Infrastructure.Extensions;

/// <summary>
/// Represents JWT header helpers.
/// </summary>
/// <remarks>This class extracts and validates JWT tokens from headers.</remarks>
public static class JwtExtensions
{
    /// <summary>
    /// Extracts a bearer token from request headers.
    /// </summary>
    /// <remarks>This method checks standard and custom token headers.</remarks>
    /// <param name="headers">The request headers.</param>
    /// <returns>The token string or an empty string.</returns>
    public static string ExtractToken(this IHeaderDictionary headers)
    {
        if (
            headers.ContainsKey("Authorization")
            && headers.TryGetValue("Authorization", out StringValues tokenHeader)
        )
        {
            return tokenHeader.ToString().Replace("Bearer", "").Trim();
        }

        if (
            headers.ContainsKey("x-app-token")
            && headers.TryGetValue("x-app-token", out tokenHeader)
        )
        {
            return tokenHeader.ToString().Replace("Bearer", "").Trim();
        }

        return string.Empty;
    }

    /// <summary>
    /// Validates whether a token string is a valid JWT.
    /// </summary>
    /// <remarks>This method returns false when parsing fails.</remarks>
    /// <param name="jwtToken">The token string.</param>
    /// <returns>True if the token is valid; otherwise, false.</returns>
    public static bool IsTokenValid(this string jwtToken)
    {
        try
        {
            jwtToken = jwtToken.Replace("Bearer", "").Trim();

            new JwtSecurityTokenHandler().ReadToken(jwtToken);

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validates whether a token string is a refresh token.
    /// </summary>
    /// <remarks>This method inspects the token claims for refresh type.</remarks>
    /// <param name="jwtToken">The token string.</param>
    /// <returns>True if the token is a refresh token; otherwise, false.</returns>
    public static bool IsRefreshTokenValid(this string jwtToken)
    {
        try
        {
            var token = new JwtSecurityTokenHandler().ReadToken(jwtToken) as JwtSecurityToken;

            bool refreshToken = token!.Claims.Any(c =>
                c.Type.Equals("typ", System.StringComparison.OrdinalIgnoreCase)
                && c.Value.Equals("Refresh", System.StringComparison.OrdinalIgnoreCase)
            );

            return refreshToken;
        }
        catch
        {
            return false;
        }
    }
}
