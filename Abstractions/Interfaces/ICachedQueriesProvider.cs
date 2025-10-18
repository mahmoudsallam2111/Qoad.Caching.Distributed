namespace Qoad.LoyaltyManager.Abstractions.Interfaces;

/// <summary>
/// Interface for cached queries providers.
/// </summary>
public interface ICachedQueriesProvider<TCacheItem>
    where TCacheItem : class
{
    Task<TCacheItem?> GetAsync(int id, CancellationToken cancellationToken = default);

    Task<List<TCacheItem>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IEnumerable<TCacheItem>> GetCachedDataAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Interface for cached queries providers with custom key type.
/// /// </summary>
public interface ICachedQueriesProvider<TCacheItem, TKey>
    where TCacheItem : class
{
    Task<TCacheItem?> GetAsync(TKey id, CancellationToken cancellationToken = default);

    Task<List<TCacheItem>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IEnumerable<TCacheItem>> GetCachedDataAsync(CancellationToken cancellationToken = default);
}

