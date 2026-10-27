using Microsoft.AspNetCore.SignalR;
using RequestProcessing.Application.Common.Interfaces;
using RequestProcessing.Application.Common.Messaging;
using RequestProcessing.Application.Devices;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Infrastructure.Notifications;
using RequestProcessing.Infrastructure.Persistence.Context;

namespace RequestProcessing.Infrastructure.Webhooks;

public partial class WebhookService : IWebhookService, IWebhookDeliveryProcessor
{
    private const int DefaultTotalRetries = 3;
    private const string DeviceWebhookMethod = "WebhookRequest";

    private readonly ApplicationDbContext _db;
    private readonly IOuterSystemService _outerSystems;
    private readonly IDeviceConnectionRegistry _connections;
    private readonly IHubContext<DeviceHub> _deviceHub;
    private readonly ISerializerService _serializer;
    private readonly IDateTimeService _dateTime;
    private readonly IWorkDispatcher _workDispatcher;

    public WebhookService(
        ApplicationDbContext db,
        IOuterSystemService outerSystems,
        IDeviceConnectionRegistry connections,
        IHubContext<DeviceHub> deviceHub,
        ISerializerService serializer,
        IDateTimeService dateTime,
        IWorkDispatcher workDispatcher)
    {
        _db = db;
        _outerSystems = outerSystems;
        _connections = connections;
        _deviceHub = deviceHub;
        _serializer = serializer;
        _dateTime = dateTime;
        _workDispatcher = workDispatcher;
    }
}
