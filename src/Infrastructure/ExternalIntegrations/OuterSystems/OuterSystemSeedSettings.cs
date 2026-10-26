namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems;

public sealed class OuterSystemSeedSettings
{
    public const string SectionName = "OuterSystemSeed";

    public string? Pepper { get; set; }

    public Dictionary<string, string> Keys { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public List<OuterSystemSeedSystem> Systems { get; set; } = [];
}

public sealed class OuterSystemSeedSystem
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public List<OuterSystemSeedDevice> Devices { get; set; } = [];
}

public sealed class OuterSystemSeedDevice
{
    public Guid Id { get; set; }

    public Guid CredentialId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool CredentialActive { get; set; } = true;

    public DateTimeOffset? ExpiresAt { get; set; }
}
