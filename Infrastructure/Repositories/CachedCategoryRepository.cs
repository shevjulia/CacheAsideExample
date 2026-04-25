using System.Text.Json;
using Domain.Categories;
using Domain.Categories.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Cache;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class CachedCategoryRepository(
    ICacheRepository cacheRepository,
    ICategoryRepository inner,
    ILogger<CachedCategoryRepository> logger,
    AppDbContext context)
    : BasicRepository<Category>(context), ICategoryRepository
{
    private const string CacheKey = "categories";

    public async Task<List<Category>> GetCategoriesByIds(List<Guid> ids)
    {
        logger.LogInformation("Getting categories from cache");
        var cachedValue = await cacheRepository.GetAsync(CacheKey);
        if (cachedValue != null)
        {
            logger.LogInformation("Categories found in cache: {CachedValue}", cachedValue);
            var cachedCategories = JsonSerializer.Deserialize<List<Category>>(cachedValue);
            return cachedCategories is not null ? cachedCategories.Where(c => ids.Contains(c.Id)).ToList() : [];
        }
        
        logger.LogInformation("Categories not found in cache, fetching from database and setting cache");
        var categories = await inner.GetAllAsync();
        await cacheRepository.SetAsync(CacheKey, JsonSerializer.Serialize(categories));

        return await inner.GetCategoriesByIds(ids);
    }

    public async Task<List<Category>> GetAllAsync()
    {
        logger.LogInformation("Getting categories from cache");
        var cachedValue = await cacheRepository.GetAsync(CacheKey);
        if (cachedValue != null)
        {
            logger.LogInformation("Categories found in cache: {CachedValue}", cachedValue);
            var cachedCategories = JsonSerializer.Deserialize<List<Category>>(cachedValue);
            return cachedCategories ?? [];
        }

        logger.LogInformation("Categories not found in cache, fetching from database and setting cache");
        var categories = await inner.GetAllAsync();
        await cacheRepository.SetAsync(CacheKey, JsonSerializer.Serialize(categories));
        
        return categories;
    }
}