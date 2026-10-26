using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Context;
using RequestProcessing.Infrastructure.Common.Services;
using System.Text;

namespace RequestProcessing.Infrastructure.Middleware;

public class RequestLoggingMiddleware : IMiddleware
{
    private static readonly HashSet<string> SensitiveHeaderNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Authorization",
        "Cookie",
        "Set-Cookie",
        "X-Api-Key"
    };

    private static readonly string[] SensitivePathFragments =
    [
        "tokens",
        "password",
        "forgot-password",
        "reset-password",
        "change-password",
        "two-factor",
        "social-medial-login",
        "jobs"
    ];

    public async Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
    {
        LogContext.PushProperty("RequestTimeUTC", DateTimeOffsetService2.UtcNow);

        var path = httpContext.Request.Path.ToString();
        var isSensitive = IsSensitivePath(path);

        string requestBody;
        if (isSensitive)
        {
            requestBody = "[Redacted] Contains Sensitive Information.";
        }
        else if (!string.IsNullOrEmpty(httpContext.Request.ContentType)
                 && httpContext.Request.ContentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
        {
            httpContext.Request.EnableBuffering();
            using var reader = new StreamReader(httpContext.Request.Body, Encoding.UTF8, true, 4096, true);
            requestBody = await reader.ReadToEndAsync();
            httpContext.Request.Body.Position = 0;
        }
        else
        {
            requestBody = string.Empty;
        }

        var safeHeaders = httpContext.Request.Headers
            .Where(h => !SensitiveHeaderNames.Contains(h.Key))
            .ToDictionary(h => h.Key, h => h.Value.ToString());

        LogContext.PushProperty("RequestBody", requestBody);
        Log.ForContext("RequestHeaders", safeHeaders, destructureObjects: true)
           .ForContext("RequestBody", requestBody)
           .Information("HTTP {RequestMethod} Request sent to {RequestPath}", httpContext.Request.Method, httpContext.Request.Path);

        await next(httpContext);
    }

    private static bool IsSensitivePath(string path) =>
        SensitivePathFragments.Any(fragment => path.Contains(fragment, StringComparison.OrdinalIgnoreCase));
}
