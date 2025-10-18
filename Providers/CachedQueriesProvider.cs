using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Qoad.LoyaltyManager.Abstractions.Interfaces;
using Volo.Abp.Domain.Entities;
using Volo.Abp.EntityFrameworkCore;

namespace Qoad.LoyaltyManager.Providers;

/// <summary>
/// Base class for cached data providers with Entity Framework Core integration.
/// </summary>
public abstract class CachedQueriesProvider<TContext, TEntity, TCacheItem, TKey>
    : ICachedQueriesProvider<TCacheItem, TKey>
    where TContext : IEfCoreDbContext
    where TEntity : class, IEntity<TKey>
    where TCacheItem : class, ICacheItem<TKey>
{
    protected readonly ICacheQueryBuilderCreator<TContext> QueryBuilderCreator;
    protected readonly ICacheManager CacheManager;
    protected readonly ICacheAppConfigurationAccessor AppConfigurationAccessor;

    // I Inject the IMemoryCache , but it never used now latter we may need to use it in some cases
    protected readonly IMemoryCache MemoryCache;
    protected readonly string CacheKey;

    protected virtual TimeSpan CacheExpiration => TimeSpan.FromHours(1);

    protected virtual bool IsCachingEnabled => AppConfigurationAccessor.IsCachingEnabled();

    protected CachedQueriesProvider(
        ICacheQueryBuilderCreator<TContext> queryBuilderCreator,
        ICacheManager cacheManager,
        ICacheAppConfigurationAccessor appConfigurationAccessor,
        IMemoryCache memoryCache,
        string cacheKey)
    {
        QueryBuilderCreator = queryBuilderCreator;
        CacheManager = cacheManager;
        AppConfigurationAccessor = appConfigurationAccessor;
        MemoryCache = memoryCache;
        CacheKey = cacheKey;
    }

    public virtual async Task<IEnumerable<TCacheItem>> GetCachedDataAsync(CancellationToken cancellationToken = default)
    {
        if (!IsCachingEnabled)
        {
            return await GetAllFromDatabaseAsync(cancellationToken);
        }

        return await CacheManager.GetOrAddAsync(
            CacheKey,
            async () => await GetAllFromDatabaseAsync(cancellationToken),
            CacheExpiration,
            cancellationToken);
    }

    public virtual async Task<TCacheItem?> GetAsync(TKey id, CancellationToken cancellationToken = default)
    {
        if (!IsCachingEnabled)
        {
            return await GetFromDatabaseAsync(id, cancellationToken);
        }

        var cacheKey = BuildCacheKey(id);

        return await CacheManager.GetOrAddAsync(
            cacheKey,
            async () => await GetFromDatabaseAsync(id, cancellationToken),
            CacheExpiration,
            cancellationToken);
    }

    public virtual async Task<List<TCacheItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await GetCachedDataAsync(cancellationToken);
        return result.ToList();
    }

    /// <summary>
    /// Builds the cache key for a specific item ID.
    /// Override to customize key generation.
    /// </summary>
    protected virtual string BuildCacheKey(TKey id)
    {
        return $"{CacheKey}:{id}";
    }

    protected virtual async Task<TCacheItem?> GetFromDatabaseAsync(TKey id, CancellationToken cancellationToken)
    {
        var query = await QueryBuilderCreator.CreateQueryable<TEntity>();
        query = ApplyIncludes(query);

        var entity = await query.FirstOrDefaultAsync(e => e.Id!.Equals(id), cancellationToken);

        if (entity == null)
            return null;

        return MapToDto(entity);
    }

    /// <summary>
    /// Loads all items from the database.
    /// Override to customize query or add filtering.
    /// </summary>
    protected virtual async Task<List<TCacheItem>> GetAllFromDatabaseAsync(CancellationToken cancellationToken)
    {
        var query = await QueryBuilderCreator.CreateQueryable<TEntity>();
        query = ApplyIncludes(query);
        query = ApplyDefaultFilters(query);

        var entities = await query.ToListAsync(cancellationToken);

        return entities.Select(MapToDto).ToList();
    }

    protected virtual TCacheItem MapToDto(TEntity entity)
    {
        var dtoType = typeof(TCacheItem);
        var entityType = typeof(TEntity);

        var dto = Activator.CreateInstance<TCacheItem>();

        foreach (var prop in dtoType.GetProperties())
        {
            var entityProp = entityType.GetProperty(prop.Name);
            if (entityProp != null && entityProp.CanRead)
            {
                prop.SetValue(dto, entityProp.GetValue(entity));
            }
        }

        return dto;
    }

    /// <summary>
    /// Apply EF Core includes for loading related entities.
    /// Override to add .Include() statements.
    /// </summary>
    protected virtual IQueryable<TEntity> ApplyIncludes(IQueryable<TEntity> query)
    {
        return query;
    }

    /// <summary>
    /// Apply default filters
    /// Override to add filtering logic.
    /// </summary>
    protected virtual IQueryable<TEntity> ApplyDefaultFilters(IQueryable<TEntity> query)
    {
        return query;
    }
}

/// <summary>
/// Base class for cached data providers with int primary key.
/// </summary>
public abstract class CachedQueriesProvider<TContext, TEntity, TCacheItem>
    : CachedQueriesProvider<TContext, TEntity, TCacheItem, int>,
        ICachedQueriesProvider<TCacheItem>
    where TContext : IEfCoreDbContext
    where TEntity : class, IEntity<int>
    where TCacheItem : class, ICacheItem<int>
{
    protected CachedQueriesProvider(
        ICacheQueryBuilderCreator<TContext> queryBuilderCreator,
        ICacheManager cacheManager,
        ICacheAppConfigurationAccessor appConfigurationAccessor,
        IMemoryCache memoryCache,
        string cacheKey)
        : base(queryBuilderCreator, cacheManager, appConfigurationAccessor, memoryCache, cacheKey)
    {
    }
}
