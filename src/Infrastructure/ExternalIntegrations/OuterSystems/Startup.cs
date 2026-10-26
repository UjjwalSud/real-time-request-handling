using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;

namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

internal static class OuterSystemStartup
{
    internal static IServiceCollection AddOuterSystems(this IServiceCollection services)
    {
        services.AddDbContext<OuterSystemDbContext>(options =>
            options.UseInMemoryDatabase(OuterSystemDbContext.DatabaseName));

        services.AddScoped<IOuterSystemService, OuterSystemService>();

        return services;
    }
}
