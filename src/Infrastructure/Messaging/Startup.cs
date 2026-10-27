using Microsoft.Extensions.DependencyInjection;
using RequestProcessing.Application.Common.Messaging;

namespace RequestProcessing.Infrastructure.Messaging;

internal static class Startup
{
    internal static IServiceCollection AddMessaging(this IServiceCollection services)
    {
        services.AddSingleton<InProcessWorkQueue>();
        services.AddSingleton<IWorkDispatcher, InProcessWorkDispatcher>();
        services.AddHostedService<WorkDispatchWorker>();
        return services;
    }
}
