namespace RequestProcessing.Application.ExternalIntegrations.OuterSystems.Models;

public sealed class OuterDeviceValidationDto
{
    public bool IsValid { get; init; }

    public string? ReasonCode { get; init; }

    public string? Message { get; init; }

    public Guid? SystemId { get; init; }

    public Guid? DeviceId { get; init; }

    public string? DeviceName { get; init; }

    public static OuterDeviceValidationDto Invalid(
        string reasonCode,
        string message,
        Guid? deviceId = null,
        Guid? systemId = null) =>
        new()
        {
            IsValid = false,
            ReasonCode = reasonCode,
            Message = message,
            DeviceId = deviceId,
            SystemId = systemId
        };

    public static OuterDeviceValidationDto Valid(Guid? deviceId, Guid? systemId, string deviceName) =>
        new()
        {
            IsValid = true,
            DeviceId = deviceId,
            SystemId = systemId,
            DeviceName = deviceName
        };
}
