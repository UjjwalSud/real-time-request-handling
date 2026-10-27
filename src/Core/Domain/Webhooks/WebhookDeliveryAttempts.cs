using RequestProcessing.Domain.Enums.Webhooks;

namespace RequestProcessing.Domain.Webhooks;

public class WebhookDeliveryAttempts
{
    public Guid Id { get; set; }

    public Guid FKWebhookRequestLogPKId { get; set; }

    public WebhookDeliveryAttemptStatus Status { get; set; }

    public string? DataSent { get; set; }

    public string? Response { get; set; }

    public DateTimeOffset? SentAt { get; set; }

    public DateTimeOffset? ResponseReceivedAt { get; set; }

    public WebhookRequestLogs? WebhookRequestLog { get; set; }
}
