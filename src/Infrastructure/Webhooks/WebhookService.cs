using Microsoft.Extensions.Logging;
using RequestProcessing.Application.Common.Interfaces;
using RequestProcessing.Application.ExternalIntegrations.OuterSystems;
using RequestProcessing.Application.Webhooks;
using RequestProcessing.Infrastructure.Persistence.Context;

namespace RequestProcessing.Infrastructure.Webhooks;

public partial class WebhookService : IWebhookService
{
    private const int DefaultTotalRetries = 3;

    private readonly ApplicationDbContext _db;
    private readonly IOuterSystemService _outerSystems;
    private readonly ISerializerService _serializer;
    private readonly ILogger<WebhookService> _logger;

    public WebhookService(
        ApplicationDbContext db,
        IOuterSystemService outerSystems,
        ISerializerService serializer,
        ILogger<WebhookService> logger)
    {
        _db = db;
        _outerSystems = outerSystems;
        _serializer = serializer;
        _logger = logger;
    }
}
