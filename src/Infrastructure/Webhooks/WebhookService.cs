using Microsoft.Extensions.Logging;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Application.Webhooks.Model.Request;
using RequestProcessing.Application.Webhooks.Model.Response;
using RequestProcessing.Shared.Common;

namespace RequestProcessing.Infrastructure.Webhooks;

public sealed class WebhookService(ILogger<WebhookService> logger) : IWebhookService
{
    public Task<WebhookResponse> AcceptAsync(WebhookRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var requestId = RequestIds.CreateRequestId();
        logger.LogInformation("Processed request {RequestId} for external request {ExternalRequestId} targeting {TargetApplicationId}", requestId, request.ExternalRequestId, request.TargetApplicationId);

        return Task.FromResult(new WebhookResponse
        {
            RequestId = requestId,
            Success = true,
            Message = Messages.WebhookProcessed
        });
    }
}
