using System.Security.Claims;
using RequestProcessing.Application.Common.Interfaces;

namespace RequestProcessing.Infrastructure.Auth;

public class CurrentUser : ICurrentUser, ICurrentUserInitializer
{
    private ClaimsPrincipal? _principal;

    public string? Name => _principal?.Identity?.Name;

    public Guid GetDeviceId() => ReadDeviceId(_principal);

    public bool IsAuthenticated() =>
        _principal?.Identity?.IsAuthenticated is true;

    public void SetCurrentUser(ClaimsPrincipal principal)
    {
        if (IsAuthenticated())
        {
            if (principal.Identity?.IsAuthenticated is true && GetDeviceId() == ReadDeviceId(principal))
            {
                return;
            }

            throw new Exception("Method reserved for in-scope initialization");
        }

        _principal = principal;
    }

    private static Guid ReadDeviceId(ClaimsPrincipal? principal)
    {
        var value = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var deviceId) ? deviceId : Guid.Empty;
    }
}
