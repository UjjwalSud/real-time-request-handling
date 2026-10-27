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

        if (key.Length == 0)
        {
            return Fail("InvalidKey", null);
        }

        var directory = Context.RequestServices.GetRequiredService<IOuterSystemService>();
        var system = await directory.FindSystemByDeviceKeyAsync(key);
        if (system?.Device is null)
        {
            return Fail("InvalidKey", null);
        }

        var device = system.Device;
        if (!device.CredentialActive)
        {
            return Fail("InactiveCredential", device.Id);
        }

        if (device.ExpiresAt is { } expiresAt && expiresAt <= DateTimeOffset.UtcNow)
        {
            return Fail("Expired", device.Id);
        }

        if (!device.IsActive)
        {
            return Fail("InactiveDevice", device.Id);
        }

        if (!system.IsActive)
        {
            return Fail("InactiveSystem", device.Id);
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, device.Id.ToString()),
            new Claim(ClaimTypes.Name, device.Name)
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
