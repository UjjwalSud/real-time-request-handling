namespace RequestProcessing.Application.Webhooks.Model;

public sealed class DeviceWebhookNotification
{
    public required Guid LogId { get; init; }

    public required Guid ReferenceNo { get; init; }

    public required string IncomingData { get; init; }
}
