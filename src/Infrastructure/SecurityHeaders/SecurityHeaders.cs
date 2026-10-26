namespace RequestProcessing.Infrastructure.SecurityHeaders;

public class SecurityHeaders
{
    /// <summary>
    /// X-Frame-Options.
    /// </summary>
    public string? XFrameOptions { get; set; }

    /// <summary>
    /// X-Content-Type-Options.
    /// </summary>
    public string? XContentTypeOptions { get; set; }

    /// <summary>
    /// Referrer-Policy.
    /// </summary>
    public string? ReferrerPolicy { get; set; }

    /// <summary>
    /// Permissions-Policy.
    /// </summary>
    public string? PermissionsPolicy { get; set; }

    public string? SameSite { get; set; }

    /// <summary>
    /// X-XSS-Protection. Not relied on as a modern XSS control; leave empty to omit.
    /// </summary>
    public string? XXSSProtection { get; set; }

    /// <summary>
    /// Cache-Control value applied to authenticated responses when set (e.g. no-store).
    /// </summary>
    public string? AuthenticatedCacheControl { get; set; }
}
