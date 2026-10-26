using Asp.Versioning;

namespace RequestProcessing.Host.Controllers.BaseControllers;

[Route("api/[controller]")]
[ApiVersionNeutral]
public class VersionNeutralApiController : BaseApiController
{
}
