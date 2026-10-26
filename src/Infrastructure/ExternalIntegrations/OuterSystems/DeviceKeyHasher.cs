using System.Security.Cryptography;
using System.Text;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

public static class DeviceKeyHasher
{
    public static string Hash(string key, string pepper)
    {
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(pepper), Encoding.UTF8.GetBytes(key));
        return Convert.ToHexString(hash);
    }

    public static bool Matches(string key, string pepper, string expectedHash)
    {
        var actual = Encoding.UTF8.GetBytes(Hash(key, pepper));
        var expected = Encoding.UTF8.GetBytes(expectedHash);
        return actual.Length == expected.Length && CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
