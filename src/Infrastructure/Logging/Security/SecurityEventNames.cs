namespace RequestProcessing.Infrastructure.Logging.Security;

public static class SecurityEventNames
{
    public const string LoginSucceeded = "Authentication.LoginSucceeded";
    public const string LoginFailed = "Authentication.LoginFailed";
    public const string AccountLocked = "Authentication.AccountLocked";
    public const string DisabledUserAttempt = "Authentication.DisabledUserAttempt";
    public const string TwoFactorChallengeIssued = "Authentication.TwoFactorChallengeIssued";
    public const string TwoFactorSucceeded = "Authentication.TwoFactorSucceeded";
    public const string TwoFactorFailed = "Authentication.TwoFactorFailed";
    public const string PasswordResetRequested = "Authentication.PasswordResetRequested";
    public const string PasswordResetCompleted = "Authentication.PasswordResetCompleted";
    public const string PasswordChanged = "Authentication.PasswordChanged";

    public const string SessionCreated = "Session.Created";
    public const string RefreshSucceeded = "Session.RefreshSucceeded";
    public const string RefreshRejected = "Session.RefreshRejected";
    public const string RotatedTokenReuseDetected = "Session.RotatedTokenReuseDetected";
    public const string Logout = "Session.Logout";
    public const string LogoutAll = "Session.LogoutAll";
    public const string SessionRevoked = "Session.Revoked";
    public const string IdleExpiryRejected = "Session.IdleExpiryRejected";
    public const string AbsoluteExpiryRejected = "Session.AbsoluteExpiryRejected";

    public const string AnonymousChallenge = "Authorization.AnonymousChallenge";
    public const string Forbidden = "Authorization.Forbidden";
    public const string PermissionDenied = "Authorization.PermissionDenied";
    public const string CrossTenantDenied = "Authorization.CrossTenantDenied";
    public const string ProtectedFileDenied = "Authorization.ProtectedFileDenied";

    public const string UserCreated = "Administration.UserCreated";
    public const string UserDeactivated = "Administration.UserDeactivated";
    public const string UserReactivated = "Administration.UserReactivated";
    public const string RoleAssignmentChanged = "Administration.RoleAssignmentChanged";
    public const string PermissionAssignmentChanged = "Administration.PermissionAssignmentChanged";
    public const string TenantChanged = "Administration.TenantChanged";
    public const string InternalAction = "Administration.InternalAction";

    public const string RateLimitRejected = "Operations.RateLimitRejected";
    public const string ExternalSecretsInitializationFailed = "Operations.ExternalSecretsInitializationFailed";
    public const string HangfireAccessDenied = "Operations.HangfireAccessDenied";
    public const string HangfireAccessGranted = "Operations.HangfireAccessGranted";
    public const string HangfireEnabled = "Operations.HangfireEnabled";
    public const string ConfigurationValidationFailed = "Operations.ConfigurationValidationFailed";
}
