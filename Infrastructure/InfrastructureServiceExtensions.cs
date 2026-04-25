using Domain.Categories;
using Domain.Products;
using Infrastructure.Data;
using Infrastructure.Data.Cache;
using Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        RegisterDbContext(services, configuration);
        RegisterEfRepositories(services);
        RegisterCache(services, configuration);
        RegisterCacheDecorators(services);

        return services;
    }

    private static void RegisterDbContext(IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationDbContext(configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."));
    }

    private static void RegisterEfRepositories(IServiceCollection services)
    {
        services.AddScoped<CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
    }
    
    private static void RegisterCache(IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection") 
                ?? throw new InvalidOperationException("Connection string 'RedisConnection' not found.")));
        services.AddSingleton<ICacheRepository, RedisRepository>();
    }
    
    private static void RegisterCacheDecorators(IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository>(sp =>
        {
            var inner = sp.GetRequiredService<CategoryRepository>();
            var cache = sp.GetService<ICacheRepository>();
            if (cache == null)
                return inner;

            return new CachedCategoryRepository(
                cache, 
                inner,
                sp.GetRequiredService<ILogger<CachedCategoryRepository>>(), 
                sp.GetRequiredService<AppDbContext>());
        });
    }

}