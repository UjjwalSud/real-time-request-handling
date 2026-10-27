namespace RequestProcessing.Application.Webhooks;

public interface IWebhookDeliveryProcessor
{
    Task ProcessWebhookAsync(Guid webhookRequestLogId, CancellationToken cancellationToken = default);

    Task ProcessPendingForDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default);
}
