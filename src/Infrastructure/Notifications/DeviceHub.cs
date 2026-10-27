using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using RequestProcessing.Application.Common.Interfaces;
using RequestProcessing.Application.Devices;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Infrastructure.Auth.DeviceKey;

namespace RequestProcessing.Infrastructure.Notifications;

[Authorize(AuthenticationSchemes = DeviceKeyDefaults.Scheme)]
public sealed class DeviceHub(
    IDeviceConnectionRegistry connections,
    ICurrentUser currentUser,
    IWebhookService webhookService) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var deviceId = currentUser.GetDeviceId();
        connections.Add(deviceId, Context.ConnectionId);
        await Clients.Caller.SendAsync("Registered", new DeviceRegistration { DeviceId = deviceId });
        await webhookService.DeliverPendingForDeviceAsync(deviceId, Context.ConnectionAborted);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var deviceId = currentUser.GetDeviceId();
        if (deviceId != Guid.Empty)
        {
            connections.Remove(deviceId, Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }
}
