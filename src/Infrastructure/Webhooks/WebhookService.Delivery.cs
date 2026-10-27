namespace RequestProcessing.Infrastructure.Webhooks;

public partial class WebhookService
{
    private Task ProcessDeliveryAsync(Guid webhookRequestLogId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Delivery / SignalR processing will be added here.
        return Task.CompletedTask;
    }
}
