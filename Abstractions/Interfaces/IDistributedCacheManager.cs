namespace Qoad.LoyaltyManager.Abstractions.Interfaces;

public interface IDistributedCacheManager
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes all cache entries for the current tenant.
    /// </summary>
    Task ClearTenantCacheAsync(CancellationToken cancellationToken = default);
}
