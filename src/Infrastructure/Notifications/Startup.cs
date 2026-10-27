using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using RequestProcessing.Application.Devices;

namespace RequestProcessing.Infrastructure.Notifications;

internal static class Startup
{
    internal static IServiceCollection AddNotifications(this IServiceCollection services)
    {
        services.AddSignalR()
            .AddHubOptions<DeviceHub>(options => options.AddFilter<DeviceHubCurrentUserFilter>());
        services.AddSingleton<IDeviceConnectionRegistry, DeviceConnectionRegistry>();
        return services;
    }

    internal static IEndpointRouteBuilder MapNotifications(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHub<DeviceHub>("/hubs/devices");
        return endpoints;
    }
}
