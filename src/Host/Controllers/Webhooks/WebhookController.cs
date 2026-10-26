using RequestProcessing.Application.Webhooks;
using RequestProcessing.Application.Webhooks.Model.Request;
using RequestProcessing.Application.Webhooks.Model.Response;
using RequestProcessing.Host.Controllers.BaseControllers;

namespace RequestProcessing.Host.Controllers.Webhooks;

public sealed class WebhookController(IWebhookService webhookService) : VersionNeutralApiController
{
    [HttpPost("receive")]
    public async Task<ActionResult<WebhookResponse>> Receive(WebhookRequest request, CancellationToken cancellationToken)
    {
        var result = await webhookService.AcceptAsync(request, cancellationToken);
        return Ok(result);
    }
}
