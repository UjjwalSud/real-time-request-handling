using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Infrastructure.Notifications;
using RequestProcessing.Infrastructure.Webhooks;

namespace RequestProcessing.Infrastructure;

public static class Startup
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddNotifications();
        services.AddScoped<IWebhookService, WebhookService>();
        return services;
    }

    public static IEndpointRouteBuilder MapInfrastructure(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapNotifications();
        return endpoints;
    }
}
