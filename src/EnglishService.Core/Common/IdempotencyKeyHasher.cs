using System.Security.Cryptography;
using System.Text;

namespace EnglishService.Core.Common;

public static class IdempotencyKeyHasher
{
    public static string Compute(byte[] data)
        => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();

    public static string Compute(string normalizedInput)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalizedInput))).ToLowerInvariant();
}
