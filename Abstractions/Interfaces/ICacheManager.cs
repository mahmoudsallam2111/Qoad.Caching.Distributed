namespace Qoad.LoyaltyManager.Abstractions.Interfaces;

/// <summary>
/// Wrapper around distributed cache with tenant isolation.
/// </summary>
public interface ICacheManager
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class;

    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
        where T : class;

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null,
        CancellationToken cancellationToken = default) where T : class;

    Task ClearTenantCacheAsync();
}
