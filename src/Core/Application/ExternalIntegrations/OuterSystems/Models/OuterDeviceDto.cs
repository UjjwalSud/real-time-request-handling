namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

public sealed class OuterDeviceDto
{
    public Guid Id { get; init; }

    public Guid OuterSystemId { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; init; }

    public bool CredentialActive { get; init; }

    public DateTimeOffset? ExpiresAt { get; init; }
}
