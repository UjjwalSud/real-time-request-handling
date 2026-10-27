using RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems;

public interface IOuterSystemService
{
    Task<OuterSystemDto?> FindSystemByDeviceKeyAsync(string key, CancellationToken cancellationToken = default);

    Task<OuterSystemDto?> FindSystemByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default);

    Task<OuterDeviceValidationDto> ValidateDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default);

    Task<OuterDeviceValidationDto> ValidateDeviceByKeyAsync(string key, CancellationToken cancellationToken = default);
}
