using Microsoft.EntityFrameworkCore;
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
            log = await _db.WebhookRequestLogs
                .AsNoTracking()
                .FirstAsync(item => item.Id == log.Id, cancellationToken);
        }

        return new WebhookResponse
        {
            RequestId = requestId,
            Success = log.Status != WebhookRequestLogStatus.WrongData &&
                      log.Status != WebhookRequestLogStatus.Error,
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
            DeviceId = request.ExternalRequestId
        };

        _db.WebhookRequestLogs.Add(log);
        await _db.SaveChangesAsync(cancellationToken);
        return log;
    }

    private WebhookDeliveryAttempts BeginDeliveryAttempt(WebhookRequestLogs log, string dataSent)
    {
        var attempt = new WebhookDeliveryAttempts
        {
            Id = Guid.NewGuid(),
            FKWebhookRequestLogPKId = log.Id,
            Status = WebhookDeliveryAttemptStatus.Sent,
            DataSent = dataSent,
            SentAt = _dateTime.UtcNow
        };

        log.Status = WebhookRequestLogStatus.Processing;
        log.CompletedRetries += 1;
        _db.WebhookDeliveryAttempts.Add(attempt);
        return attempt;
    }

    private void MarkDeliverySucceeded(WebhookRequestLogs log, WebhookDeliveryAttempts attempt, string response)
    {
        attempt.Status = WebhookDeliveryAttemptStatus.Succeeded;
        attempt.Response = response;
        attempt.ResponseReceivedAt = _dateTime.UtcNow;
        log.Status = WebhookRequestLogStatus.Processed;
        log.Message = null;
    }

    private void MarkDeliveryFailed(WebhookRequestLogs log, WebhookDeliveryAttempts attempt, string response)
    {
        attempt.Status = WebhookDeliveryAttemptStatus.Failed;
        attempt.Response = response;
        attempt.ResponseReceivedAt = _dateTime.UtcNow;

        if (log.CompletedRetries >= log.TotalRetries)
        {
            log.Status = WebhookRequestLogStatus.Error;
            log.Message = "Delivery failed after maximum retries.";
        }
        else
        {
            log.Status = WebhookRequestLogStatus.Processing;
            log.Message = "Delivery failed; waiting to retry when device is connected.";
        }
    }

    private async Task ParkForSignalRConnectionAsync(WebhookRequestLogs log, CancellationToken cancellationToken)
    {
        if (log.Status == WebhookRequestLogStatus.Processing)
        {
            return;
        }

        log.Status = WebhookRequestLogStatus.Processing;
        log.Message = "Waiting for device SignalR connection.";
        await _db.SaveChangesAsync(cancellationToken);
    }
}
