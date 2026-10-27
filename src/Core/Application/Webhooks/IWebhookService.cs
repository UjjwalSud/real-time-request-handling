using RequestProcessing.Application.Webhooks.Model.Request;
using RequestProcessing.Application.Webhooks.Model.Response;

namespace RequestProcessing.Application.Webhooks;

public interface IWebhookService
{
    Task<WebhookResponse> AcceptAsync(WebhookRequest request, CancellationToken cancellationToken);

    Task DeliverPendingForDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default);
}
