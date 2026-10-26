namespace RequestProcessing.Domain;

public class DeviceCredential
{
    public Guid Id { get; set; }

    public Guid DeviceId { get; set; }

    public string KeyHash { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTimeOffset? ExpiresAt { get; set; }
}
