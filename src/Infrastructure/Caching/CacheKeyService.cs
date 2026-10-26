using RequestProcessing.Application.Common.Caching;

namespace RequestProcessing.Infrastructure.Caching;

public class CacheKeyService : ICacheKeyService
{
    public string GetCacheKey(CacheKeys name, object id) => $"{name}-{id}";
}
