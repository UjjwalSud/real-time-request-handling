namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

public class OuterDeviceRecord
{
    public Guid Id { get; set; }

    public Guid OuterSystemId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool CredentialActive { get; set; }

    public DateTimeOffset? ExpiresAt { get; set; }

    public OuterSystemRecord? OuterSystem { get; set; }
}
