using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace RequestProcessing.Infrastructure.Auth.DeviceKey;

public sealed class DeviceKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly ICurrentUserInitializer _currentUser;

    public DeviceKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ICurrentUserInitializer currentUser)
        : base(options, logger, encoder)
    {
        _currentUser = currentUser;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!TryReadPresentedKey(out var key))
        {
            return AuthenticateResult.NoResult();
        }

        var directory = Context.RequestServices.GetRequiredService<IOuterSystemService>();
        var validation = await directory.ValidateDeviceByKeyAsync(key);
        if (!validation.IsValid)
        {
            return Fail(validation.ReasonCode ?? "InvalidKey", validation.DeviceId == Guid.Empty ? null : validation.DeviceId);
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, validation.DeviceId.ToString()),
            new Claim(ClaimTypes.Name, validation.DeviceName ?? string.Empty)
        };
        var identity = new ClaimsIdentity(claims, DeviceKeyDefaults.Scheme);
        var principal = new ClaimsPrincipal(identity);
        _currentUser.SetCurrentUser(principal);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, DeviceKeyDefaults.Scheme));
    }

    private bool TryReadPresentedKey(out string key)
    {
        if (Request.Headers.TryGetValue(HeaderNames.Authorization, out var headerValue))
        {
            var headerKey = DeviceKeyDefaults.ReadKey(headerValue.ToString());
            if (headerKey is not null)
            {
                key = headerKey;
                return true;
            }
        }

        if (Request.Query.TryGetValue("access_token", out var accessToken))
        {
            var token = accessToken.ToString();
            key = DeviceKeyDefaults.ReadKey(token) ?? token;
            return true;
        }

        key = string.Empty;
        return false;
    }

    private AuthenticateResult Fail(string reasonCode, Guid? deviceId)
    {
        Logger.LogWarning(
            "Device key authentication failed. ReasonCode={ReasonCode} DeviceId={DeviceId}",
            reasonCode,
            deviceId);
        return AuthenticateResult.Fail(reasonCode);
    }
}
