using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using RequestProcessing.Infrastructure.Auth;

namespace RequestProcessing.Infrastructure.Notifications;

internal sealed class DeviceHubCurrentUserFilter : IHubFilter
{
    public Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
    {
        SetCurrentUser(context);
        return next(context);
    }

    public Task OnDisconnectedAsync(
        HubLifetimeContext context,
        Exception? exception,
        Func<HubLifetimeContext, Exception?, Task> next)
    {
        SetCurrentUser(context);
        return next(context, exception);
    }

    private static void SetCurrentUser(HubLifetimeContext context)
    {
        if (context.Context.User is not { } user)
        {
            return;
        }

        context.ServiceProvider.GetRequiredService<ICurrentUserInitializer>().SetCurrentUser(user);
    }
}
