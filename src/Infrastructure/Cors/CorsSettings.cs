namespace RequestProcessing.Infrastructure.Cors;

public class CorsSettings
{
    public bool AllowAnyOrigin { get; set; }

    public string[] AllowedOrigins { get; set; } = [];

    public string[] AllowedHeaders { get; set; } =
    [
        "Authorization",
        "Content-Type",
        "Accept",
        "X-SignalR-User-Agent"
    ];

    public string[] AllowedMethods { get; set; } =
    [
        "GET",
        "POST",
        "PUT",
        "DELETE"
    ];

    /// <summary>
    /// Browser credentials are not required for the JWT Bearer API policy.
    /// </summary>
    public bool AllowCredentials { get; set; }
}
