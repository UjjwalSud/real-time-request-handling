namespace RequestProcessing.Application.Common.Interfaces;

public interface ICurrentUser
{
    string? Name { get; }

    Guid GetDeviceId();

    bool IsAuthenticated();
}
