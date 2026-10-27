namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

public sealed class OuterSystemDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; init; }

    public OuterDeviceDto? Device { get; init; }
}
