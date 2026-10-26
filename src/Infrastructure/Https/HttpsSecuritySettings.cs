namespace RequestProcessing.Infrastructure.Https;

public class HttpsSecuritySettings
{
    public bool EnableHttpsRedirection { get; set; } = true;

    public bool EnableHsts { get; set; }

    public int HstsMaxAgeDays { get; set; } = 1;

    public bool IncludeSubDomains { get; set; }

    public bool Preload { get; set; }

    public int? HttpsPort { get; set; }

    public ForwardedHeadersSettings ForwardedHeaders { get; set; } = new();
}

public class ForwardedHeadersSettings
{
    public bool Enabled { get; set; }

    public int ForwardLimit { get; set; } = 1;

    public List<string> KnownProxies { get; set; } = [];

    public List<string> KnownNetworks { get; set; } = [];

    /// <summary>
    /// When true, clears ASP.NET defaults and re-adds only configured proxies/networks.
    /// Must only be true when at least one KnownProxies or KnownNetworks entry is supplied.
    /// </summary>
    public bool ClearKnownNetworksAndProxies { get; set; }
}
