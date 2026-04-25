namespace Infrastructure.Data.Cache;

public interface ICacheRepository
{
    public Task SetAsync(string cacheKey, string value);
    public Task<string?> GetAsync(string cacheKey);
}