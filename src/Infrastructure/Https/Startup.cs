using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace RequestProcessing.Infrastructure.Https;

internal static class Startup
{
    internal static IServiceCollection AddHttpsSecurity(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<HttpsSecuritySettings>(config.GetSection(nameof(HttpsSecuritySettings)));

        // Validate immediately so misconfiguration fails at startup (not on first request).
        var startupSettings = config.GetSection(nameof(HttpsSecuritySettings)).Get<HttpsSecuritySettings>()
                              ?? new HttpsSecuritySettings();
        ValidateForwardedHeadersSettings(startupSettings.ForwardedHeaders);

        services.AddHsts(_ => { });
        services.AddOptions<HstsOptions>()
            .Configure<IOptions<HttpsSecuritySettings>>((hsts, httpsOptions) =>
            {
                var settings = httpsOptions.Value;
                hsts.MaxAge = TimeSpan.FromDays(Math.Max(1, settings.HstsMaxAgeDays));
                hsts.IncludeSubDomains = settings.IncludeSubDomains;
                hsts.Preload = settings.Preload;
                hsts.ExcludedHosts.Clear();
            });

        services.AddOptions<HttpsRedirectionOptions>()
            .Configure<IOptions<HttpsSecuritySettings>>((httpsRedirect, httpsOptions) =>
            {
                if (httpsOptions.Value.HttpsPort is { } httpsPort)
                {
                    httpsRedirect.HttpsPort = httpsPort;
                }
            });

        services.AddOptions<ForwardedHeadersOptions>()
            .Configure<IOptions<HttpsSecuritySettings>>((options, httpsOptions) =>
            {
                var forwarded = httpsOptions.Value.ForwardedHeaders;
                if (!forwarded.Enabled)
                {
                    return;
                }

                ValidateForwardedHeadersSettings(forwarded);

                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                options.ForwardLimit = forwarded.ForwardLimit > 0 ? forwarded.ForwardLimit : 1;

                var proxies = forwarded.KnownProxies
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .Select(p => p.Trim())
                    .ToList();
                var networks = forwarded.KnownNetworks
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Select(n => n.Trim())
                    .ToList();

                if (forwarded.ClearKnownNetworksAndProxies)
                {
                    options.KnownProxies.Clear();
                    options.KnownNetworks.Clear();
                }

                foreach (var proxy in proxies)
                {
                    if (!IPAddress.TryParse(proxy, out var address))
                    {
                        throw new InvalidOperationException(
                            $"HttpsSecuritySettings:ForwardedHeaders:KnownProxies contains an invalid IP address: '{proxy}'.");
                    }

                    options.KnownProxies.Add(address);
                }

                foreach (var network in networks)
                {
                    options.KnownNetworks.Add(ParseNetwork(network));
                }
            });

        return services;
    }

    internal static IApplicationBuilder UseHttpsSecurity(this IApplicationBuilder app, IConfiguration config)
    {
        var settings = app.ApplicationServices.GetRequiredService<IOptions<HttpsSecuritySettings>>().Value;
        ValidateForwardedHeadersSettings(settings.ForwardedHeaders);

        if (settings.ForwardedHeaders.Enabled)
        {
            app.UseForwardedHeaders();
        }

        return app;
    }

    internal static IApplicationBuilder UseHttpsSecurityAfterExceptionMiddleware(this IApplicationBuilder app, IConfiguration config)
    {
        var settings = app.ApplicationServices.GetRequiredService<IOptions<HttpsSecuritySettings>>().Value;

        if (settings.EnableHsts)
        {
            app.UseHsts();
        }

        if (settings.EnableHttpsRedirection)
        {
            app.UseHttpsRedirection();
        }

        return app;
    }

    internal static void ValidateForwardedHeadersSettings(ForwardedHeadersSettings forwarded)
    {
        if (!forwarded.Enabled)
        {
            return;
        }

        var hasProxy = forwarded.KnownProxies.Any(p => !string.IsNullOrWhiteSpace(p));
        var hasNetwork = forwarded.KnownNetworks.Any(n => !string.IsNullOrWhiteSpace(n));

        if (!hasProxy && !hasNetwork)
        {
            throw new InvalidOperationException(
                "HttpsSecuritySettings:ForwardedHeaders is Enabled but both KnownProxies and KnownNetworks are empty. " +
                "Client Infrastructure must supply at least one trusted proxy IP or trusted network CIDR before forwarded headers can be enabled. " +
                "Set ForwardedHeaders.Enabled to false for local development, or configure KnownProxies and/or KnownNetworks.");
        }

        if (forwarded.ClearKnownNetworksAndProxies && !hasProxy && !hasNetwork)
        {
            throw new InvalidOperationException(
                "HttpsSecuritySettings:ForwardedHeaders.ClearKnownNetworksAndProxies cannot be true when KnownProxies and KnownNetworks are empty.");
        }
    }

    private static Microsoft.AspNetCore.HttpOverrides.IPNetwork ParseNetwork(string value)
    {
        var parts = value.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 2
            || !IPAddress.TryParse(parts[0], out var prefix)
            || !int.TryParse(parts[1], out var prefixLength))
        {
            throw new InvalidOperationException(
                $"HttpsSecuritySettings:ForwardedHeaders:KnownNetworks contains an invalid CIDR: '{value}'. Expected format: x.x.x.x/nn");
        }

        return new Microsoft.AspNetCore.HttpOverrides.IPNetwork(prefix, prefixLength);
    }
}
