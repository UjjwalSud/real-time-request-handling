namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

public sealed class OuterDevice
{
    public Guid Id { get; init; }

    public Guid OuterSystemId { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; init; }
}
