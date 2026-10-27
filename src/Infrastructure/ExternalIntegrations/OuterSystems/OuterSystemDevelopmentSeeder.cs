using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

internal sealed class OuterSystemDevelopmentSeeder(
    IHostEnvironment environment,
    IOptions<OuterSystemSeedSettings> options,
    IServiceScopeFactory scopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        var settings = options.Value;
        Validate(settings);

        await using var scope = scopeFactory.CreateAsyncScope();
        var outerSystems = scope.ServiceProvider.GetRequiredService<OuterSystemDbContext>();

        if (await outerSystems.OuterSystems.AnyAsync(cancellationToken))
        {
            return;
        }

        foreach (var system in settings.Systems)
        {
            var systemRecord = new OuterSystemRecord
            {
                Id = system.Id,
                Name = system.Name,
                IsActive = system.IsActive
            };

            foreach (var device in system.Devices)
            {
                systemRecord.Devices.Add(new OuterDeviceRecord
                {
                    Id = device.Id,
                    OuterSystemId = system.Id,
                    Name = device.Name,
                    Key = device.Key,
                    IsActive = device.IsActive,
                    CredentialActive = device.CredentialActive,
                    ExpiresAt = device.ExpiresAt
                });
            }

            outerSystems.OuterSystems.Add(systemRecord);
        }

        await outerSystems.SaveChangesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static void Validate(OuterSystemSeedSettings settings)
    {
        if (settings.Systems.Count == 0)
        {
            throw new InvalidOperationException("OuterSystemSeed has no systems.");
        }

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var system in settings.Systems)
        {
            if (system.Id == Guid.Empty || string.IsNullOrWhiteSpace(system.Name))
            {
                throw new InvalidOperationException("OuterSystemSeed contains a system without an id or name.");
            }

            if (system.Devices.Count == 0)
            {
                throw new InvalidOperationException($"OuterSystemSeed system {system.Name} has no devices.");
            }

            foreach (var device in system.Devices)
            {
                if (device.Id == Guid.Empty || string.IsNullOrWhiteSpace(device.Name))
                {
                    throw new InvalidOperationException($"OuterSystemSeed system {system.Name} contains a device without an id or name.");
                }

                if (!names.Add(device.Name))
                {
                    throw new InvalidOperationException($"OuterSystemSeed device {device.Name} is listed more than once.");
                }

                if (string.IsNullOrWhiteSpace(device.Key))
                {
                    throw new InvalidOperationException($"OuterSystemSeed is missing a key for device {device.Name}.");
                }
            }
        }
    }
}
