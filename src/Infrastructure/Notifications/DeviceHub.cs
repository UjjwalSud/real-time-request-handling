using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using RequestProcessing.Application.Common.Interfaces;
using RequestProcessing.Application.Devices;
using RequestProcessing.Infrastructure.Auth.DeviceKey;

namespace RequestProcessing.Infrastructure.Notifications;

[Authorize(AuthenticationSchemes = DeviceKeyDefaults.Scheme)]
public sealed class DeviceHub(IDeviceConnectionRegistry connections, ICurrentUser currentUser, ILogger<DeviceHub> logger) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var deviceId = currentUser.GetDeviceId();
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
        var deviceId = currentUser.GetDeviceId();
        if (deviceId != Guid.Empty)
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
}
