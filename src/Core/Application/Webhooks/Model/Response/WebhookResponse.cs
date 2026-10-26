namespace RequestProcessing.Application.Webhooks.Model.Response;

public sealed class WebhookResponse
{
    public required string RequestId { get; init; }

    public required bool Success { get; init; }

    public required string Message { get; init; }
}
