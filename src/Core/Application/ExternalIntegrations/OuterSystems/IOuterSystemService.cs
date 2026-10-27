using RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems;

public interface IOuterSystemService
{
    Task<OuterSystemDto?> FindSystemByDeviceKeyAsync(string key, CancellationToken cancellationToken = default);
}
