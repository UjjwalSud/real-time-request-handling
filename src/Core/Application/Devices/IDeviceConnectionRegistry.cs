namespace RequestProcessing.Application.Devices;

public interface IDeviceConnectionRegistry
{
    void Add(Guid deviceId, string connectionId);

    void Remove(Guid deviceId, string connectionId);

    IReadOnlyCollection<string> GetConnectionIds(Guid deviceId);
}
