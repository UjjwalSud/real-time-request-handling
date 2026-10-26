namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

public sealed class OuterSystem
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; init; }
}
