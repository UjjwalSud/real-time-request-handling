namespace RequestProcessing.Shared.Common;

public static class RequestIds
{
    public static string CreateRequestId() =>
        $"REQ-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";
}
