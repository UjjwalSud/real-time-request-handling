using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Context;
using RequestProcessing.Application.Common.Interfaces;
using RequestProcessing.Infrastructure.Common.Services;

namespace RequestProcessing.Infrastructure.Middleware;

public class ResponseLoggingMiddleware : IMiddleware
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

    private readonly ICurrentUser _currentUser;

    public ResponseLoggingMiddleware(ICurrentUser currentUser) => _currentUser = currentUser;

    public async Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
    {
        var originalBody = httpContext.Response.Body;
        using var newBody = new MemoryStream();
        httpContext.Response.Body = newBody;
        await next(httpContext);

        var path = httpContext.Request.Path.ToString();
        var isSensitive = SensitivePathFragments.Any(fragment => path.Contains(fragment, StringComparison.OrdinalIgnoreCase));

        string responseBody;
        if (isSensitive)
        {
            responseBody = "[Redacted] Contains Sensitive Information.";
        }
        else
        {
            newBody.Seek(0, SeekOrigin.Begin);
            responseBody = await new StreamReader(httpContext.Response.Body).ReadToEndAsync();
        }

        var userId = _currentUser.GetUserId();
        var tenantId = _currentUser.GetTenant();
        if (userId != Guid.Empty)
        {
            LogContext.PushProperty("UserId", userId);
        }

        if (tenantId != -1)
        {
            LogContext.PushProperty("Tenant", tenantId);
        }

        LogContext.PushProperty("StatusCode", httpContext.Response.StatusCode);
        LogContext.PushProperty("ResponseTimeUTC", DateTimeOffsetService2.UtcNow);

        var safeHeaders = httpContext.Response.Headers
            .Where(h => !SensitiveHeaderNames.Contains(h.Key))
            .ToDictionary(h => h.Key, h => h.Value.ToString());

        Log.ForContext("ResponseHeaders", safeHeaders, destructureObjects: true)
           .ForContext("ResponseBody", responseBody)
           .Information(
               "HTTP {RequestMethod} Request to {RequestPath} has Status Code {StatusCode}.",
               httpContext.Request.Method,
               httpContext.Request.Path,
               httpContext.Response.StatusCode);

        newBody.Seek(0, SeekOrigin.Begin);
        await newBody.CopyToAsync(originalBody);
    }
}
