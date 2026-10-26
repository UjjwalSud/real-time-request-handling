namespace RequestProcessing.Infrastructure.RateLimiting;

public class RateLimitSettings
{
    public bool Enabled { get; set; } = true;

    public RateLimitPolicySettings General { get; set; } = new() { PermitLimit = 120, WindowSeconds = 60 };

    public RateLimitPolicySettings Authentication { get; set; } = new() { PermitLimit = 10, WindowSeconds = 60 };

    public RateLimitPolicySettings PasswordReset { get; set; } = new() { PermitLimit = 3, WindowMinutes = 15 };

    public RateLimitPolicySettings Registration { get; set; } = new() { PermitLimit = 5, WindowMinutes = 15 };

    public RateLimitPolicySettings TwoFactor { get; set; } = new() { PermitLimit = 5, WindowMinutes = 10 };

    public RateLimitPolicySettings RefreshToken { get; set; } = new() { PermitLimit = 30, WindowSeconds = 60 };

    public RateLimitPolicySettings SocialLogin { get; set; } = new() { PermitLimit = 10, WindowSeconds = 60 };

    public RateLimitPolicySettings AnonymousParticipant { get; set; } = new() { PermitLimit = 20, WindowMinutes = 5 };

    public RateLimitPolicySettings StripeWebhook { get; set; } = new() { PermitLimit = 120, WindowSeconds = 60 };
}

public class RateLimitPolicySettings
{
    public int PermitLimit { get; set; }

    public int WindowSeconds { get; set; }

    public int WindowMinutes { get; set; }

    public int QueueLimit { get; set; }

    public TimeSpan GetWindow()
    {
        if (WindowMinutes > 0)
        {
            return TimeSpan.FromMinutes(WindowMinutes);
        }

        return TimeSpan.FromSeconds(WindowSeconds > 0 ? WindowSeconds : 60);
    }
}

public static class RateLimitPolicyNames
{
    public const string General = "General";
    public const string Authentication = "Authentication";
    public const string PasswordReset = "PasswordReset";
    public const string Registration = "Registration";
    public const string TwoFactor = "TwoFactor";
    public const string RefreshToken = "RefreshToken";
    public const string SocialLogin = "SocialLogin";
    public const string AnonymousParticipant = "AnonymousParticipant";
    public const string StripeWebhook = "StripeWebhook";
}
