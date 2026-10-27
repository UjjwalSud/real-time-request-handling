using Microsoft.EntityFrameworkCore;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

public sealed class OuterSystemService(OuterSystemDbContext outerSystems) : IOuterSystemService
{
    public async Task<OuterSystemDto?> FindSystemByDeviceKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        var record = await outerSystems.OuterDevices
            .AsNoTracking()
            .Include(device => device.OuterSystem)
            .FirstOrDefaultAsync(device => device.Key == key, cancellationToken);

        if (record?.OuterSystem is null)
        {
            return null;
        }

        return ToModel(record.OuterSystem, record);
    }

    private static OuterSystemDto ToModel(OuterSystemRecord system, OuterDeviceRecord device) =>
        new()
        {
            Id = system.Id,
            Name = system.Name,
            IsActive = system.IsActive,
            Device = ToModel(device)
        };

    private static OuterDeviceDto ToModel(OuterDeviceRecord record) =>
        new()
        {
            Id = record.Id,
            OuterSystemId = record.OuterSystemId,
            Name = record.Name,
            IsActive = record.IsActive,
            CredentialActive = record.CredentialActive,
            ExpiresAt = record.ExpiresAt
        };
}
