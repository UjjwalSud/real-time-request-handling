using System.Collections.Concurrent;
using RequestProcessing.Application.Devices;

namespace RequestProcessing.Infrastructure.Notifications;

public sealed class DeviceConnectionRegistry : IDeviceConnectionRegistry
{
    private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<string, byte>> _connections = new();

    public void Add(Guid deviceId, string connectionId)
    {
        var connections = _connections.GetOrAdd(deviceId, _ => new ConcurrentDictionary<string, byte>(StringComparer.Ordinal));
        connections[connectionId] = 0;
    }

    public void Remove(Guid deviceId, string connectionId)
    {
        if (!_connections.TryGetValue(deviceId, out var connections))
        {
            return;
        }

        connections.TryRemove(connectionId, out _);
        if (connections.IsEmpty)
        {
            _connections.TryRemove(new KeyValuePair<Guid, ConcurrentDictionary<string, byte>>(deviceId, connections));
        }
    }

    public IReadOnlyCollection<string> GetConnectionIds(Guid deviceId)
    {
        if (!_connections.TryGetValue(deviceId, out var connections))
        {
            return [];
        }

        return connections.Keys.ToArray();
    }
}
