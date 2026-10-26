using RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems;

public interface IOuterSystemService
{
    Task<OuterSystem?> FindSystemAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OuterDevice?> FindDeviceAsync(Guid id, CancellationToken cancellationToken = default);
}
