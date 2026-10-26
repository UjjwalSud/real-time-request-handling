namespace RequestProcessing.Infrastructure.ExternalIntegrations.OuterSystems.DbModels;

public class OuterSystemRecord
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public ICollection<OuterDeviceRecord> Devices { get; set; } = new List<OuterDeviceRecord>();
}
