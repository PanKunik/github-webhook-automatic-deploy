using System.Security.Cryptography;

namespace PanKunik.NET.Github.Webhooks.Utilities;

public static class HmacHelper
{
    public static string ComputeSignatureOfBody(byte[] secretBytes, byte[] bodyBytes)
    {
        using var hmac = new HMACSHA256(secretBytes);
        var hashBytes = hmac.ComputeHash(bodyBytes);
        return "sha256=" + BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }
}