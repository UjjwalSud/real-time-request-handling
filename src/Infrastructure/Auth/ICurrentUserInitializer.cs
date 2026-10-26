using System.Security.Claims;

namespace RequestProcessing.Infrastructure.Auth;

public interface ICurrentUserInitializer
{
    void SetCurrentUser(ClaimsPrincipal principal);
}
