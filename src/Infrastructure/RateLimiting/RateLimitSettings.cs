namespace RequestProcessing.Infrastructure.RateLimiting;

public class RateLimitSettings
{
    public bool Enabled { get; set; } = true;

    public RateLimitPolicySettings General { get; set; } = new() { PermitLimit = 120, WindowSeconds = 60 };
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
}
