namespace RequestProcessing.Domain.Enums.Webhooks;

public enum WebhookRequestLogStatus
{
    ToBeProcessed = 0,
    Processing = 1,
    Processed = 2,
    Error = 3,
    WrongData = 4
}
