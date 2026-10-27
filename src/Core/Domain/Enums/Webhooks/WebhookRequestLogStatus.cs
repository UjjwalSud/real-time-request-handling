namespace RequestProcessing.Domain.Enums.Webhooks;

public enum WebhookRequestLogStatus
{
    ToBeProcessed = 0,
    Processed = 1,
    Error = 2,
    WrongData = 3
}
