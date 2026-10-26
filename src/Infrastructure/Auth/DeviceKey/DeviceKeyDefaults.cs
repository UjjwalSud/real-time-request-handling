namespace RequestProcessing.Infrastructure.Auth.DeviceKey;

public static class DeviceKeyDefaults
{
    public const string Scheme = "DeviceKey";

    public static string? ReadKey(string authorizationHeader)
    {
        var value = authorizationHeader.Trim();
        var recognized = false;

        if (StartsWithScheme(value, "Bearer"))
        {
            recognized = true;
            value = value["Bearer".Length..].TrimStart();
        }

        if (StartsWithScheme(value, Scheme))
        {
            recognized = true;
            value = value[Scheme.Length..].TrimStart();
        }

        if (!recognized)
        {
            return null;
        }

        return value;
    }

    private static bool StartsWithScheme(string value, string scheme) =>
        value.StartsWith(scheme, StringComparison.OrdinalIgnoreCase)
        && (value.Length == scheme.Length || char.IsWhiteSpace(value[scheme.Length]));
}
