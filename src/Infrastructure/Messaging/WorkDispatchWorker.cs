using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Application.Webhooks.Work;

namespace RequestProcessing.Infrastructure.Messaging;

internal sealed class WorkDispatchWorker(
    InProcessWorkQueue queue,
    IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var work in queue.Reader.ReadAllAsync(stoppingToken))
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var processor = scope.ServiceProvider.GetRequiredService<IWebhookDeliveryProcessor>();

            switch (work)
            {
                case DeliverWebhookWork deliverWebhook:
                    await processor.ProcessWebhookAsync(deliverWebhook.WebhookRequestLogId, stoppingToken);
                    break;

                case DeliverPendingForDeviceWork deliverPending:
                    await processor.ProcessPendingForDeviceAsync(deliverPending.DeviceId, stoppingToken);
                    break;
            }
        }
    }
}
