using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace CashFlow.Infrastructure.Cache;

internal static class CacheKeyHelper
{
    private const int DbKeyMaxLength = 50;
    private static readonly Regex TableNameRegex = new("^[A-Za-z0-9_]+$");

    internal static string ApplyPrefix(string key, string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix))
        {
            return key;
        }

        return $"{prefix}:{key}";
    }

    internal static string BuildDbKey(string key, string prefix)
    {
        var fullKey = ApplyPrefix(key, prefix);
        if (fullKey.Length <= DbKeyMaxLength)
        {
            return fullKey;
        }

        using var sha1 = SHA1.Create();
        var hashBytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(fullKey));
        var hash = Convert.ToHexString(hashBytes).ToLowerInvariant();
        return $"h:{hash}";
    }

    internal static void ValidateTableName(string tableName)
    {
        if (string.IsNullOrWhiteSpace(tableName) || !TableNameRegex.IsMatch(tableName))
        {
            throw new ArgumentException("Invalid cache table name.", nameof(tableName));
        }
    }
}
