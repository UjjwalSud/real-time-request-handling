using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RequestProcessing.Infrastructure.Logging.Security;

namespace RequestProcessing.Infrastructure.Cors;

internal sealed class CorsSettingsValidator : IValidateOptions<CorsSettings>
{
    private static readonly HashSet<string> ApprovedHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Authorization",
        "Content-Type",
        "Accept",
        "X-SignalR-User-Agent"
    };

    private static readonly HashSet<string> ApprovedMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "GET",
        "POST",
        "PUT",
        "DELETE"
    };

    private readonly IHostEnvironment _environment;

    public CorsSettingsValidator(IHostEnvironment environment) => _environment = environment;

    public ValidateOptionsResult Validate(string? name, CorsSettings options)
    {
        var failures = new List<string>();

        if (!options.AllowAnyOrigin && (options.AllowedOrigins is null || options.AllowedOrigins.Length == 0))
        {
            Fail(failures, nameof(CorsSettings.AllowedOrigins), "EmptyOriginList");
        }
        else
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var origin in options.AllowedOrigins)
            {
                if (string.IsNullOrWhiteSpace(origin) || !string.Equals(origin, origin.Trim(), StringComparison.Ordinal))
                {
                    Fail(failures, nameof(CorsSettings.AllowedOrigins), "InvalidOriginFormat");
                    continue;
                }

                if (origin.Contains('*', StringComparison.Ordinal))
                {
                    Fail(failures, nameof(CorsSettings.AllowedOrigins), "WildcardOrigin");
                    continue;
                }

                if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                    || !string.IsNullOrEmpty(uri.UserInfo)
                    || !string.IsNullOrEmpty(uri.Query)
                    || !string.IsNullOrEmpty(uri.Fragment)
                    || uri.AbsolutePath is not ("/" or ""))
                {
                    Fail(failures, nameof(CorsSettings.AllowedOrigins), "InvalidOriginUri");
                    continue;
                }

                if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
                {
                    Fail(failures, nameof(CorsSettings.AllowedOrigins), "InvalidOriginScheme");
                    continue;
                }

                if (!_environment.IsDevelopment()
                    && string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
                {
                    Fail(failures, nameof(CorsSettings.AllowedOrigins), "HttpOriginOutsideDevelopment");
                    continue;
                }

                var normalized = $"{uri.Scheme.ToLowerInvariant()}://{uri.Authority.ToLowerInvariant()}";
                if (!seen.Add(normalized))
                {
                    Fail(failures, nameof(CorsSettings.AllowedOrigins), "DuplicateOrigin");
                }
            }
        }

        if (options.AllowCredentials && !options.AllowAnyOrigin)
        {
            Fail(failures, nameof(CorsSettings.AllowCredentials), "CredentialsNotAllowedForBearerApi");
        }

        ValidateAllowList(failures, nameof(CorsSettings.AllowedHeaders), options.AllowedHeaders, ApprovedHeaders);
        ValidateAllowList(failures, nameof(CorsSettings.AllowedMethods), options.AllowedMethods, ApprovedMethods);

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }

    private static void ValidateAllowList(
        List<string> failures,
        string key,
        string[]? values,
        HashSet<string> approved)
    {
        if (values is null || values.Length == 0)
        {
            Fail(failures, key, "EmptyAllowList");
            return;
        }

        foreach (var value in values)
        {
            if (string.IsNullOrWhiteSpace(value) || !approved.Contains(value.Trim()))
            {
                Fail(failures, key, "UnapprovedAllowListValue");
            }
        }
    }

    private static void Fail(List<string> failures, string key, string reasonCode)
    {
        SecurityEventLogger.Warning(
            SecurityEventNames.ConfigurationValidationFailed,
            "CORS configuration validation failed.",
            reasonCode: reasonCode);

        failures.Add($"{nameof(CorsSettings)}:{key} failed validation ({reasonCode}).");
    }
}
