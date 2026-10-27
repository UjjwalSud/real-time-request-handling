using Asp.Versioning;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Infrastructure.Auth;
using RequestProcessing.Infrastructure.Caching;
using RequestProcessing.Infrastructure.Common;
using RequestProcessing.Infrastructure.Cors;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;
using RequestProcessing.Infrastructure.Https;
using RequestProcessing.Infrastructure.Messaging;
using RequestProcessing.Infrastructure.Middleware;
using RequestProcessing.Infrastructure.Notifications;
using RequestProcessing.Infrastructure.OpenApi;
using RequestProcessing.Infrastructure.Persistence;
using RequestProcessing.Infrastructure.RateLimiting;
using RequestProcessing.Infrastructure.SecurityHeaders;
using RequestProcessing.Infrastructure.Webhooks;

namespace RequestProcessing.Infrastructure;

public static class Startup
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        return services
            .AddApiVersioning()
            .AddHttpsSecurity(config)
            .AddRateLimiting(config)
            .AddCaching(config)
            .AddCorsPolicy(config)
            .AddExceptionMiddleware()
            .AddCurrentUser()
            .AddNotifications()
            .AddOpenApiDocumentation(config)
            .AddRequestLogging(config)
            .AddRouting(options => options.LowercaseUrls = true)
            .AddServices()
            .AddPersistence()
            .AddMessaging()
            .AddOuterSystems()
            .AddDeviceKeyAuthentication()
            .AddAuthorization()
            .AddScoped<WebhookService>()
            .AddScoped<IWebhookService>(sp => sp.GetRequiredService<WebhookService>())
            .AddScoped<IWebhookDeliveryProcessor>(sp => sp.GetRequiredService<WebhookService>());
    }

    private static IServiceCollection AddApiVersioning(this IServiceCollection services) =>
        services.AddApiVersioning(config =>
        {
            config.DefaultApiVersion = new ApiVersion(1, 0);
            config.AssumeDefaultVersionWhenUnspecified = true;
            config.ReportApiVersions = true;
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        })
        .Services;

    public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder builder, IConfiguration config)
    {
        return builder
            .UseHttpsSecurity(config)
            .UseExceptionMiddleware()
            .UseHttpsSecurityAfterExceptionMiddleware(config)
            .UseSecurityHeaders(config)
            .UseRouting()
            .UseCorsPolicy()
            .UseAuthentication()
            .UseCurrentUser()
            .UseRateLimiting(config)
            .UseAuthorization()
            .UseRequestLogging(config)
            .UseOpenApiDocumentation(config);
    }

    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapControllers();
        builder.MapNotifications();
        return builder;
    }
}
