namespace Qoad.LoyaltyManager.Abstractions.Interfaces;

/// <summary>
/// Marker interface for cache items with a primary key.
/// </summary>
public interface ICacheItem<TKey>
{
    TKey Id { get; set; }
}
