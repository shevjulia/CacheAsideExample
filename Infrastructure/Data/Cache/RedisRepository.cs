using StackExchange.Redis;

namespace Infrastructure.Data.Cache;

public class RedisRepository(IConnectionMultiplexer connection) : ICacheRepository
{
    private readonly IDatabase _db = connection.GetDatabase();

    public async Task SetAsync(string cacheKey, string value)
    {
        await _db.StringSetAsync(cacheKey, value, TimeSpan.FromMinutes(10));
    }

    public async Task<string?> GetAsync(string cacheKey)
    {
        return await _db.StringGetAsync(cacheKey);
    }
}