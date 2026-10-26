namespace RequestProcessing.Host.Controllers.BaseControllers;

[Route("api/v{version:apiVersion}/[controller]")]
public class VersionedApiController : BaseApiController
{
}
