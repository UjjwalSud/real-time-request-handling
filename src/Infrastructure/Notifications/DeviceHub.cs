using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using RequestProcessing.Application.Devices;
using RequestProcessing.Infrastructure.Auth.DeviceKey;

namespace RequestProcessing.Infrastructure.Notifications;

[Authorize(AuthenticationSchemes = DeviceKeyDefaults.Scheme)]
public sealed class DeviceHub(IDeviceConnectionRegistry connections, ILogger<DeviceHub> logger) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var deviceId = GetDeviceId();
        connections.Add(deviceId, Context.ConnectionId);
        logger.LogInformation(
            "Device connection added. DeviceId={DeviceId} ConnectionId={ConnectionId} ActiveConnections={ActiveConnections}",
            deviceId,
            Context.ConnectionId,
            connections.GetConnectionIds(deviceId).Count);
        await Clients.Caller.SendAsync("Registered", new DeviceRegistration { DeviceId = deviceId });
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (TryGetDeviceId(out var deviceId))
        {
            connections.Remove(deviceId, Context.ConnectionId);
            logger.LogInformation(
                "Device connection removed. DeviceId={DeviceId} ConnectionId={ConnectionId} ActiveConnections={ActiveConnections}",
                deviceId,
                Context.ConnectionId,
                connections.GetConnectionIds(deviceId).Count);
        }

        await base.OnDisconnectedAsync(exception);
    }

    private Guid GetDeviceId()
    {
        if (!TryGetDeviceId(out var deviceId))
        {
            throw new HubException("Device id is missing from the connection.");
        }

        return deviceId;
    }

    private bool TryGetDeviceId(out Guid deviceId)
    {
        var value = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out deviceId);
    }
}
