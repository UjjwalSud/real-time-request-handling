using RequestProcessing.Application.Common.Messaging;

namespace RequestProcessing.Application.Webhooks.Work;

public sealed record DeliverWebhookWork(Guid WebhookRequestLogId) : IWorkItem;
