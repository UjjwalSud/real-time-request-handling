using Microsoft.Extensions.Logging;
using RequestProcessing.Application.Webhooks.Model.Request;
using RequestProcessing.Application.Webhooks.Model.Response;
using RequestProcessing.Domain.Enums.Webhooks;
using RequestProcessing.Domain.Webhooks;
using RequestProcessing.Shared.Common;

namespace RequestProcessing.Infrastructure.Webhooks;

public partial class WebhookService
{
    public async Task<WebhookResponse> AcceptAsync(WebhookRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var requestId = RequestIds.CreateRequestId();
        var log = await InsertRequestLogAsync(request, cancellationToken);

        if (log.Status == WebhookRequestLogStatus.ToBeProcessed)
        {
            await ProcessDeliveryAsync(log.Id, cancellationToken);
        }

        _logger.LogInformation(
            "Accepted webhook {RequestId}. ReferenceNo={ReferenceNo} DeviceId={DeviceId} LogId={LogId} Status={Status} Message={Message}",
            requestId,
            log.ReferenceNo,
            log.DeviceId,
            log.Id,
            log.Status,
            log.Message);

        return new WebhookResponse
        {
            RequestId = requestId,
            Success = log.Status == WebhookRequestLogStatus.ToBeProcessed,
            Message = log.Message ?? Messages.WebhookProcessed
        };
    }

    private async Task<WebhookRequestLogs> InsertRequestLogAsync(
        WebhookRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _outerSystems.ValidateDeviceAsync(request.ExternalRequestId, cancellationToken);

        var log = new WebhookRequestLogs
        {
            Id = Guid.NewGuid(),
            ReferenceNo = Guid.NewGuid(),
            IncomingData = _serializer.Serialize(request),
            Message = validation.Message,
            Status = validation.IsValid
                ? WebhookRequestLogStatus.ToBeProcessed
                : WebhookRequestLogStatus.WrongData,
            TotalRetries = DefaultTotalRetries,
            CompletedRetries = 0,
            SystemId = validation.SystemId,
            DeviceId = validation.DeviceId
        };

        _db.WebhookRequestLogs.Add(log);
        await _db.SaveChangesAsync(cancellationToken);
        return log;
    }
}
