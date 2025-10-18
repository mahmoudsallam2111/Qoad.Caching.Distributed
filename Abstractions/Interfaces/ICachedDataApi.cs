namespace Qoad.LoyaltyManager.Abstractions.Interfaces;

/// <summary>
/// Base interface for cached data APIs (marker interface).
/// </summary>
public interface ICachedDataApi
{
}

/// <summary>
/// Generic interface for cached data APIs.
/// All cached data APIs should implement this interface with a single method: GetGlobalDataAsync.
/// </summary>
public interface ICachedDataApi<TCachedEntity, TKey> : ICachedDataApi
    where TCachedEntity : ICacheItem<TKey>
{
    Task<IEnumerable<TCachedEntity>> GetGlobalDataAsync(params object[] args);
}

/// <summary>
/// Simplified interface for cached data APIs with int primary key (most common case).
/// </summary>
public interface ICachedDataApi<TCachedEntity> : ICachedDataApi<TCachedEntity, int>
    where TCachedEntity : ICacheItem<int>
{
}
