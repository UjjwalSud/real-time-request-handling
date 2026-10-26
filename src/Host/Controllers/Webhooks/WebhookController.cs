using Microsoft.AspNetCore.Mvc;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Application.Webhooks.Model.Request;
using RequestProcessing.Application.Webhooks.Model.Response;

namespace RequestProcessing.Host.Controllers.Webhooks;

[ApiController]
[Route("api/webhook")]
public sealed class WebhookController(IWebhookService webhookService) : ControllerBase
{
    [HttpPost("receive")]
    public async Task<ActionResult<WebhookResponse>> Receive(WebhookRequest request, CancellationToken cancellationToken)
    {
        var result = await webhookService.AcceptAsync(request, cancellationToken);
        return Ok(result);
    }
}
