using Qoad.LoyaltyManager.Abstractions.Interfaces;

namespace Qoad.LoyaltyManager.Services;

/// <summary>
/// Default implementation of ICacheManager.
/// Delegates to IDistributedCacheManager for actual cache operations.
/// </summary>
public class DefaultCacheManager : ICacheManager
{
    private readonly IDistributedCacheManager _distributedCacheManager;

    public DefaultCacheManager(IDistributedCacheManager distributedCacheManager)
    {
        _distributedCacheManager = distributedCacheManager;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        return await _distributedCacheManager.GetAsync<T>(key, cancellationToken);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        await _distributedCacheManager.SetAsync(key, value, expiration, cancellationToken);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await _distributedCacheManager.RemoveAsync(key, cancellationToken);
    }

    public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        return await _distributedCacheManager.GetOrAddAsync(key, factory, expiration, cancellationToken);
    }

    public async Task ClearTenantCacheAsync()
    {
        await _distributedCacheManager.ClearTenantCacheAsync();
    }
}

