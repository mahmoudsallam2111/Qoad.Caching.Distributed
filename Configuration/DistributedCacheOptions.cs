namespace Qoad.LoyaltyManager.Configuration;

/// <summary>
/// Configuration options for distributed caching with Redis.
/// </summary>
public class DistributedCacheOptions
{
    public const string SectionName = "Redis";

    public bool IsEnabled { get; set; } = false;

    public string Configuration { get; set; } = "localhost:6379";

    public string KeyPrefix { get; set; } = "app";

    /// <summary>
    /// Gets or sets the Redis database ID to use ID (0-15 typically).
    /// Default: -1 (uses default database)
    /// </summary>
    public int DatabaseId { get; set; } = -1;

    public TimeSpan DefaultExpiration { get; set; } = TimeSpan.FromHours(1);
    public TimeSpan? SlidingExpiration { get; set; }
}
