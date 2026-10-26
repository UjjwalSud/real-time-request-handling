using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace RequestProcessing.Infrastructure.Cors;

internal static class Startup
{
    private const string CorsPolicy = nameof(CorsPolicy);

    internal static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<CorsSettings>()
            .BindConfiguration(nameof(CorsSettings))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<CorsSettings>, CorsSettingsValidator>();

        return services.AddCors(opt =>
            opt.AddPolicy(CorsPolicy, policy =>
            {
                var settings = config.GetSection(nameof(CorsSettings)).Get<CorsSettings>()
                               ?? new CorsSettings();

                policy.WithOrigins(settings.AllowedOrigins)
                    .WithHeaders(settings.AllowedHeaders)
                    .WithMethods(settings.AllowedMethods);

                // JWT Bearer does not require browser credentials on the normal API policy.
            }));
    }

    internal static IApplicationBuilder UseCorsPolicy(this IApplicationBuilder app) =>
        app.UseCors(CorsPolicy);
}
