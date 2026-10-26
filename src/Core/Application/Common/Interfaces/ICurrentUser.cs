using System.Security.Claims;

namespace RequestProcessing.Application.Common.Interfaces;

public interface ICurrentUser
{
    string? Name { get; }

    Guid GetUserId();

    string? GetUserEmail();

    int GetTenant();

    Guid GetTenantUniqueId();

    Guid? GetSessionId();

    bool IsAuthenticated();

    bool IsInRole(string role);

    IEnumerable<Claim>? GetUserClaims();
}
