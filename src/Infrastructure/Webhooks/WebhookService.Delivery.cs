using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RequestProcessing.Application.Webhooks.Model;
using RequestProcessing.Application.Webhooks.Work;
using RequestProcessing.Domain.Enums.Webhooks;
using RequestProcessing.Domain.Webhooks;

namespace RequestProcessing.Infrastructure.Webhooks;

public partial class WebhookService
{
    public Task DeliverPendingForDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        if (deviceId == Guid.Empty)
        {
            return Task.CompletedTask;
        }

        return _workDispatcher.DispatchAsync(new DeliverPendingForDeviceWork(deviceId), cancellationToken).AsTask();
    }

    private Task ProcessDeliveryAsync(Guid webhookRequestLogId, CancellationToken cancellationToken) =>
        _workDispatcher.DispatchAsync(new DeliverWebhookWork(webhookRequestLogId), cancellationToken).AsTask();

    public async Task ProcessWebhookAsync(Guid webhookRequestLogId, CancellationToken cancellationToken = default)
    {
        var log = await _db.WebhookRequestLogs
            .FirstOrDefaultAsync(item => item.Id == webhookRequestLogId, cancellationToken);

        if (log is null ||
            (log.Status != WebhookRequestLogStatus.ToBeProcessed &&
             log.Status != WebhookRequestLogStatus.Processing))
        {
            return;
        }

        await TryDeliverAsync(log, cancellationToken);
    }

    public async Task ProcessPendingForDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        if (deviceId == Guid.Empty)
        {
            return;
        }

        var pending = await _db.WebhookRequestLogs
            .Where(log =>
                log.DeviceId == deviceId &&
                (log.Status == WebhookRequestLogStatus.ToBeProcessed ||
                 log.Status == WebhookRequestLogStatus.Processing))
            .OrderBy(log => log.Id)
            .ToListAsync(cancellationToken);

        foreach (var log in pending)
        {
            await TryDeliverAsync(log, cancellationToken);
        }
    }

    private async Task TryDeliverAsync(WebhookRequestLogs log, CancellationToken cancellationToken)
    {
        if (log.DeviceId is not { } deviceId || deviceId == Guid.Empty)
        {
            log.Status = WebhookRequestLogStatus.Error;
            log.Message = "Device id is missing on webhook log.";
            await _db.SaveChangesAsync(cancellationToken);
            return;
        }

        var connectionIds = _connections.GetConnectionIds(deviceId);
        if (connectionIds.Count == 0)
        {
            await ParkForSignalRConnectionAsync(log, cancellationToken);
            return;
        }

        var notification = new DeviceWebhookNotification
        {
            LogId = log.Id,
            ReferenceNo = log.ReferenceNo,
            IncomingData = log.IncomingData
        };

        var attempt = BeginDeliveryAttempt(log, _serializer.Serialize(notification));

        try
        {
            await _deviceHub.Clients.Clients(connectionIds.ToList()).SendAsync(
                DeviceWebhookMethod,
                notification,
                cancellationToken);

            MarkDeliverySucceeded(log, attempt, "Delivered to device connection(s).");
        }
        catch (Exception ex)
        {
            MarkDeliveryFailed(log, attempt, ex.Message);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
