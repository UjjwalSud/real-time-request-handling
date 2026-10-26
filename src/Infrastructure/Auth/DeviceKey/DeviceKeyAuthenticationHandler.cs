using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;
using RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;
using RequestProcessing.Infrastructure.Persistence.Context;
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
        if (!Request.Headers.TryGetValue(HeaderNames.Authorization, out var headerValue))
        {
            return AuthenticateResult.NoResult();
        }

        var header = headerValue.ToString();
        const string prefix = DeviceKeyDefaults.Scheme + " ";
        if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        var key = header[prefix.Length..].Trim();
        if (key.Length == 0)
        {
            return Fail("InvalidKey", null);
        }

        var pepper = Context.RequestServices.GetRequiredService<IOptions<OuterSystemSeedSettings>>().Value.Pepper;
        if (string.IsNullOrWhiteSpace(pepper))
        {
            return Fail("InvalidKey", null);
        }

        var hash = DeviceKeyHasher.Hash(key, pepper);
        var credentials = Context.RequestServices.GetRequiredService<ApplicationDbContext>();
        var credential = await credentials.DeviceCredentials
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.KeyHash == hash);

        if (credential is null || !DeviceKeyHasher.Matches(key, pepper, credential.KeyHash))
        {
            return Fail("InvalidKey", null);
        }

        if (!credential.IsActive)
        {
            return Fail("InactiveCredential", credential.DeviceId);
        }

        if (credential.ExpiresAt is { } expiresAt && expiresAt <= DateTimeOffset.UtcNow)
        {
            return Fail("Expired", credential.DeviceId);
        }

        var directory = Context.RequestServices.GetRequiredService<IOuterSystemService>();
        var device = await directory.FindDeviceAsync(credential.DeviceId);
        if (device is null || !device.IsActive)
        {
            return Fail("InactiveDevice", credential.DeviceId);
        }

        var system = await directory.FindSystemAsync(device.OuterSystemId);
        if (system is null || !system.IsActive)
        {
            return Fail("InactiveSystem", credential.DeviceId);
        }

        var claims = new[]
        {
            new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, device.Id.ToString()),
            new System.Security.Claims.Claim(ClaimTypes.Name, device.Name)
        };
        var identity = new ClaimsIdentity(claims, DeviceKeyDefaults.Scheme);
        var principal = new ClaimsPrincipal(identity);
        _currentUser.SetCurrentUser(principal);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, DeviceKeyDefaults.Scheme));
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
