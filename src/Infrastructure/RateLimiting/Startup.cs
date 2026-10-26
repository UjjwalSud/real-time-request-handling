using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace RequestProcessing.Infrastructure.RateLimiting;

internal static class Startup
{
    internal static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<RateLimitSettings>(config.GetSection(nameof(RateLimitSettings)));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
            {
                var httpContext = context.HttpContext;
                var deviceId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                               ?? httpContext.User.FindFirstValue("sub");

                Logging.Security.SecurityEventLogger.Warning(
                    Logging.Security.SecurityEventNames.RateLimitRejected,
                    "Rate limit rejected.",
                    reasonCode: "RateLimitExceeded",
                    deviceId: deviceId,
                    httpContext: httpContext);

                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    httpContext.Response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString();
                }

                httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await httpContext.Response.WriteAsync("Too Many Requests", cancellationToken);
            };

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                var settings = GetSettings(httpContext);
                if (!settings.Enabled)
                {
                    return RateLimitPartition.GetNoLimiter("disabled");
                }

                return CreateFixedWindowLimiter(
                    ResolveGeneralPartition(httpContext),
                    settings.General);
            });

            options.AddPolicy(RateLimitPolicyNames.General, httpContext =>
            {
                if (!GetSettings(httpContext).Enabled)
                {
                    return RateLimitPartition.GetNoLimiter("disabled");
                }

                return CreateFixedWindowLimiter(
                    ResolveGeneralPartition(httpContext),
                    GetSettings(httpContext).General);
            });
        });

        return services;
    }

    internal static IApplicationBuilder UseRateLimiting(this IApplicationBuilder app, IConfiguration config)
    {
        var settings = app.ApplicationServices.GetRequiredService<IOptions<RateLimitSettings>>().Value;
        if (settings.Enabled)
        {
            app.UseRateLimiter();
        }

        return app;
    }

    private static RateLimitSettings GetSettings(HttpContext httpContext) =>
        httpContext.RequestServices.GetRequiredService<IOptionsSnapshot<RateLimitSettings>>().Value;

    private static RateLimitPartition<string> CreateFixedWindowLimiter(string partitionKey, RateLimitPolicySettings policy) =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = Math.Max(1, policy.PermitLimit),
                Window = policy.GetWindow(),
                QueueLimit = Math.Max(0, policy.QueueLimit),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                AutoReplenishment = true
            });

    private static string ResolveGeneralPartition(HttpContext httpContext)
    {
        if (httpContext.User.Identity?.IsAuthenticated == true)
        {
            var deviceId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                           ?? httpContext.User.FindFirstValue("sub");
            if (!string.IsNullOrWhiteSpace(deviceId))
            {
                return $"device:{deviceId}";
            }
        }

        return ResolveIpPartition(httpContext);
    }

    private static string ResolveIpPartition(HttpContext httpContext)
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString();
        return string.IsNullOrWhiteSpace(ip) ? "ip:unknown" : $"ip:{ip}";
    }
}
