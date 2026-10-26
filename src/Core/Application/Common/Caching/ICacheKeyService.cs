namespace RequestProcessing.Application.Common.Caching;

public interface ICacheKeyService : IScopedService
{
    string GetCacheKey(CacheKeys name, object id);
}
