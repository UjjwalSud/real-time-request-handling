using Microsoft.EntityFrameworkCore;
using RequestProcessing.Application.Common.Interfaces;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

public sealed class OuterSystemService(
    OuterSystemDbContext outerSystems,
    IDateTimeService dateTime) : IOuterSystemService
{
    public async Task<OuterSystemDto?> FindSystemByDeviceKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        var record = await outerSystems.OuterDevices
            .AsNoTracking()
            .Include(device => device.OuterSystem)
            .FirstOrDefaultAsync(device => device.Key == key, cancellationToken);

        return ToSystemWithDevice(record);
    }

    public async Task<OuterSystemDto?> FindSystemByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        var record = await outerSystems.OuterDevices
            .AsNoTracking()
            .Include(device => device.OuterSystem)
            .FirstOrDefaultAsync(device => device.Id == deviceId, cancellationToken);

        return ToSystemWithDevice(record);
    }

    public async Task<OuterDeviceValidationDto> ValidateDeviceAsync(
        Guid deviceId,
        CancellationToken cancellationToken = default)
    {
        if (deviceId == Guid.Empty)
        {
            return OuterDeviceValidationDto.Invalid(
                "DeviceIdRequired",
                "Device id is required.");
        }

        var system = await FindSystemByDeviceIdAsync(deviceId, cancellationToken);
        if (system?.Device is null)
        {
            return OuterDeviceValidationDto.Invalid(
                "DeviceNotFound",
                "Device not found.",
                deviceId);
        }

        return ValidateLoadedSystem(system);
    }

    public async Task<OuterDeviceValidationDto> ValidateDeviceByKeyAsync(
        string key,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return OuterDeviceValidationDto.Invalid(
                "InvalidKey",
                "Device key is required.");
        }

        var system = await FindSystemByDeviceKeyAsync(key, cancellationToken);
        if (system?.Device is null)
        {
            return OuterDeviceValidationDto.Invalid(
                "InvalidKey",
                "Device not found.");
        }

        return ValidateLoadedSystem(system);
    }

    private OuterDeviceValidationDto ValidateLoadedSystem(OuterSystemDto system)
    {
        var device = system.Device!;

        if (!device.IsActive)
        {
            return OuterDeviceValidationDto.Invalid(
                "InactiveDevice",
                "Device found but inactive.",
                device.Id,
                system.Id);
        }

        if (!device.CredentialActive)
        {
            return OuterDeviceValidationDto.Invalid(
                "InactiveCredential",
                "Device found but credential is inactive.",
                device.Id,
                system.Id);
        }

        if (device.ExpiresAt is { } expiresAt && expiresAt <= dateTime.UtcNow)
        {
            return OuterDeviceValidationDto.Invalid(
                "Expired",
                "Device found but credential is expired.",
                device.Id,
                system.Id);
        }

        if (!system.IsActive)
        {
            return OuterDeviceValidationDto.Invalid(
                "InactiveSystem",
                "Device found but outer system is inactive.",
                device.Id,
                system.Id);
        }

        return OuterDeviceValidationDto.Valid(device.Id, system.Id, device.Name);
    }

    private static OuterSystemDto? ToSystemWithDevice(OuterDeviceRecord? record)
    {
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
