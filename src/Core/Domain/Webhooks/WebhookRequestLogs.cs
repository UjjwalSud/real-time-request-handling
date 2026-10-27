using RequestProcessing.Domain.Enums.Webhooks;

namespace RequestProcessing.Domain.Webhooks;

public class WebhookRequestLogs
{
    public Guid Id { get; set; }

    public Guid ReferenceNo { get; set; }

    public string IncomingData { get; set; } = string.Empty;

    public string? Message { get; set; }

    public WebhookRequestLogStatus Status { get; set; }

    public int TotalRetries { get; set; }

    public int CompletedRetries { get; set; }

    public Guid? SystemId { get; set; }

    public Guid? DeviceId { get; set; }

    public ICollection<WebhookDeliveryAttempts> DeliveryAttempts { get; set; } = new List<WebhookDeliveryAttempts>();
}
