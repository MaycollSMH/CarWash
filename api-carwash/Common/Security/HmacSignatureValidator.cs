using System.Security.Cryptography;
using System.Text;

namespace CarWash.Api.Common.Security;

/// <summary>
/// Validates HMAC-SHA256 signatures from AWOARA webhook payloads.
/// </summary>
public static class HmacSignatureValidator
{
    /// <summary>
    /// Validates a webhook payload against a received HMAC-SHA256 signature.
    /// </summary>
    /// <param name="payload">The raw JSON payload string.</param>
    /// <param name="receivedSignature">The signature from the X-Awoara-Signature header (format: sha256=hexdigest).</param>
    /// <param name="secret">The shared webhook secret.</param>
    /// <returns>True if the signature is valid; otherwise false.</returns>
    public static bool Validate(string payload, string receivedSignature, string secret)
    {
        if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(receivedSignature))
            return false;

        var key = Encoding.UTF8.GetBytes(secret);
        var data = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(key);
        var computed = hmac.ComputeHash(data);
        var computedHex = "sha256=" + Convert.ToHexString(computed).ToLowerInvariant();

        return string.Equals(computedHex, receivedSignature, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Generates a signature for a given payload and secret. Useful for testing.
    /// </summary>
    public static string Generate(string payload, string secret)
    {
        var key = Encoding.UTF8.GetBytes(secret);
        var data = Encoding.UTF8.GetBytes(payload);
        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(data);
        return "sha256=" + Convert.ToHexString(hash).ToLowerInvariant();
    }
}
