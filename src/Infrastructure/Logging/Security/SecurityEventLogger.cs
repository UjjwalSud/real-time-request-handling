using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Events;

namespace RequestProcessing.Infrastructure.Logging.Security;

public static class SecurityEventLogger
{
    public const string EventCategory = "Security";

    public static ILogger ForEvent(
        string eventName,
        string outcome,
        string? reasonCode = null,
        string? deviceId = null,
        string? authenticationMethod = null,
        string? correlationId = null,
        string? errorId = null,
        string? requestPath = null,
        string? httpMethod = null,
        string? remoteIp = null,
        HttpContext? httpContext = null)
    {
        if (httpContext is not null)
        {
            requestPath ??= httpContext.Request.Path.Value;
            httpMethod ??= httpContext.Request.Method;
            remoteIp ??= httpContext.Connection.RemoteIpAddress?.ToString();
            correlationId ??= httpContext.TraceIdentifier;
        }

        var logger = Log.ForContext("EventCategory", EventCategory)
            .ForContext("EventName", eventName)
            .ForContext("Outcome", outcome);

        if (!string.IsNullOrWhiteSpace(reasonCode))
        {
            logger = logger.ForContext("ReasonCode", reasonCode);
        }

        if (!string.IsNullOrWhiteSpace(deviceId))
        {
            logger = logger.ForContext("DeviceId", deviceId);
        }

        if (!string.IsNullOrWhiteSpace(authenticationMethod))
        {
            logger = logger.ForContext("AuthenticationMethod", authenticationMethod);
        }

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            logger = logger.ForContext("CorrelationId", correlationId);
        }

        if (!string.IsNullOrWhiteSpace(errorId))
        {
            logger = logger.ForContext("ErrorId", errorId);
        }

        if (!string.IsNullOrWhiteSpace(requestPath))
        {
            logger = logger.ForContext("RequestPath", requestPath);
        }

        if (!string.IsNullOrWhiteSpace(httpMethod))
        {
            logger = logger.ForContext("HttpMethod", httpMethod);
        }

        if (!string.IsNullOrWhiteSpace(remoteIp))
        {
            logger = logger.ForContext("RemoteIp", remoteIp);
        }

        return logger;
    }

    public static void Write(
        LogEventLevel level,
        string eventName,
        string outcome,
        string message,
        string? reasonCode = null,
        string? deviceId = null,
        string? authenticationMethod = null,
        string? correlationId = null,
        string? errorId = null,
        string? requestPath = null,
        string? httpMethod = null,
        string? remoteIp = null,
        HttpContext? httpContext = null)
    {
        ForEvent(
                eventName,
                outcome,
                reasonCode,
                deviceId,
                authenticationMethod,
                correlationId,
                errorId,
                requestPath,
                httpMethod,
                remoteIp,
                httpContext)
            .Write(level, message);
    }

    public static void Information(
        string eventName,
        string message,
        string? reasonCode = null,
        string? deviceId = null,
        string? authenticationMethod = null,
        string? remoteIp = null,
        HttpContext? httpContext = null) =>
        Write(
            LogEventLevel.Information,
            eventName,
            "Success",
            message,
            reasonCode,
            deviceId,
            authenticationMethod,
            remoteIp: remoteIp,
            httpContext: httpContext);

    public static void Warning(
        string eventName,
        string message,
        string? reasonCode = null,
        string? deviceId = null,
        string? authenticationMethod = null,
        string? remoteIp = null,
        HttpContext? httpContext = null) =>
        Write(
            LogEventLevel.Warning,
            eventName,
            "Failure",
            message,
            reasonCode,
            deviceId,
            authenticationMethod,
            remoteIp: remoteIp,
            httpContext: httpContext);

    public static void Error(
        string eventName,
        string message,
        string? reasonCode = null,
        string? deviceId = null,
        HttpContext? httpContext = null) =>
        Write(
            LogEventLevel.Error,
            eventName,
            "Failure",
            message,
            reasonCode,
            deviceId,
            httpContext: httpContext);
}
