using Microsoft.EntityFrameworkCore;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

public sealed class OuterSystemService(OuterSystemDbContext outerSystems) : IOuterSystemService
{
    public async Task<OuterSystem?> FindSystemAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await outerSystems.OuterSystems
            .AsNoTracking()
            .FirstOrDefaultAsync(system => system.Id == id, cancellationToken);

        return record is null ? null : ToModel(record);
    }

    public async Task<OuterDevice?> FindDeviceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await outerSystems.OuterDevices
            .AsNoTracking()
            .FirstOrDefaultAsync(device => device.Id == id, cancellationToken);

        return record is null ? null : ToModel(record);
    }

    private static OuterSystem ToModel(OuterSystemRecord record) =>
        new()
        {
            Id = record.Id,
            Name = record.Name,
            IsActive = record.IsActive
        };

    private static OuterDevice ToModel(OuterDeviceRecord record) =>
        new()
        {
            Id = record.Id,
            OuterSystemId = record.OuterSystemId,
            Name = record.Name,
            IsActive = record.IsActive
        };
}
