using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Qoad.LoyaltyManager.Abstractions.Interfaces;
using Volo.Abp.MultiTenancy;

namespace Qoad.LoyaltyManager.Services;

/// <summary>
/// Default implementation of <see cref="IDistributedCacheManager"/> with multi-tenant support.
/// Automatically prefixes cache keys with tenant ID for complete isolation.
/// </summary>
public class DistributedCacheManager : IDistributedCacheManager
{
    private readonly IDistributedCache _distributedCache;
    private readonly ICurrentTenant _currentTenant;
    private readonly IOptionsMonitor<DistributedCacheOptions> _options;
    private readonly ILogger<DistributedCacheManager> _logger;
    private readonly IConnectionMultiplexer? _connectionMultiplexer;

    private const string HostPrefix = "host";

    public DistributedCacheManager(
        IDistributedCache distributedCache,
        ICurrentTenant currentTenant,
        IOptionsMonitor<DistributedCacheOptions> options,
        ILogger<DistributedCacheManager> logger,
        IConnectionMultiplexer? connectionMultiplexer = null)
    {
        _distributedCache = distributedCache;
        _currentTenant = currentTenant;
        _options = options;
        _logger = logger;
        _connectionMultiplexer = connectionMultiplexer;
    }

    /// <inheritdoc />
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        if (!_options.CurrentValue.IsEnabled)
        {
            _logger.LogDebug("Cache is disabled, returning null for key: {Key}", key);
            return default;
        }

        try
        {
            var fullKey = BuildFullKey(key);
            var cachedData = await _distributedCache.GetStringAsync(fullKey, cancellationToken);

            if (cachedData == null)
            {
                _logger.LogDebug("Cache miss for key: {Key}", fullKey);
                return default;
            }

            _logger.LogDebug("Cache hit for key: {Key}", fullKey);
            return JsonConvert.DeserializeObject<T>(cachedData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache for key: {Key}", key);
            return default;
        }
    }

    /// <inheritdoc />
    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        if (!_options.CurrentValue.IsEnabled)
        {
            _logger.LogDebug("Cache is disabled, skipping set for key: {Key}", key);
            return;
        }

        try
        {
            var fullKey = BuildFullKey(key);
            var serializedData = JsonConvert.SerializeObject(value);
            
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? _options.CurrentValue.DefaultExpiration
            };

            if (_options.CurrentValue.SlidingExpiration.HasValue)
            {
                cacheOptions.SlidingExpiration = _options.CurrentValue.SlidingExpiration;
            }

            await _distributedCache.SetStringAsync(fullKey, serializedData, cacheOptions, cancellationToken);
            _logger.LogDebug("Cache set for key: {Key}, expiration: {Expiration}", fullKey, cacheOptions.AbsoluteExpirationRelativeToNow);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache for key: {Key}", key);
        }
    }

    /// <inheritdoc />
    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        if (!_options.CurrentValue.IsEnabled)
        {
            _logger.LogDebug("Cache is disabled, skipping remove for key: {Key}", key);
            return;
        }

        try
        {
            var fullKey = BuildFullKey(key);
            await _distributedCache.RemoveAsync(fullKey, cancellationToken);
            _logger.LogDebug("Cache removed for key: {Key}", fullKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache for key: {Key}", key);
        }
    }

    /// <inheritdoc />
    public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        if (!_options.CurrentValue.IsEnabled)
        {
            _logger.LogDebug("Cache is disabled, executing factory directly for key: {Key}", key);
            return await factory();
        }

        try
        {
            // Try to get from cache first
            var cachedValue = await GetAsync<T>(key, cancellationToken);
            if (cachedValue != null)
            {
                return cachedValue;
            }

            // Not in cache, execute factory
            _logger.LogDebug("Cache miss, executing factory for key: {Key}", key);
            var value = await factory();

            // Only cache non-null values
            if (value != null)
            {
                await SetAsync(key, value, expiration, cancellationToken);
            }

            return value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetOrAddAsync for key: {Key}", key);
            // Fallback to factory if caching fails
            return await factory();
        }
    }

    /// <inheritdoc />
    public async Task ClearTenantCacheAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.CurrentValue.IsEnabled || _connectionMultiplexer == null)
        {
            _logger.LogWarning("Cache is disabled or Redis connection multiplexer is not available. Cannot clear tenant cache.");
            return;
        }

        try
        {
            var tenantPrefix = GetTenantPrefix();
            var keyPattern = $"*:{tenantPrefix}:*";
            
            var server = _connectionMultiplexer.GetServer(_connectionMultiplexer.GetEndPoints().First());
            var databaseId = _options.CurrentValue.DatabaseId >= 0 
                ? _options.CurrentValue.DatabaseId 
                : 0;
            var database = _connectionMultiplexer.GetDatabase(databaseId);
            
            var keys = new List<RedisKey>();

            // Collect all keys matching the pattern
            await foreach (var key in server.KeysAsync(databaseId, pattern: keyPattern))
            {
                keys.Add(key);
            }

            // Delete all collected keys using Redis database directly
            if (keys.Count > 0)
            {
                await database.KeyDeleteAsync(keys.ToArray());
                _logger.LogInformation("Cleared {KeyCount} cache entries for tenant: {TenantId}", keys.Count, _currentTenant.Id?.ToString() ?? "host");
            }
            else
            {
                _logger.LogInformation("No cache entries found for tenant: {TenantId}", _currentTenant.Id?.ToString() ?? "host");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing tenant cache");
        }
    }

    /// <summary>
    /// Builds the full cache key with tenant prefix.
    /// Format: {TenantId}:{Key} or host:{Key}
    /// Note: KeyPrefix is already handled by Redis InstanceName, so we don't include it here
    /// </summary>
    private string BuildFullKey(string key)
    {
        var tenantPrefix = GetTenantPrefix();
        return $"{tenantPrefix}:{key}";
    }

    /// <summary>
    /// Gets the tenant prefix based on the current tenant context.
    /// Returns "host" if no tenant is set, otherwise returns the tenant ID.
    /// </summary>
    private string GetTenantPrefix()
    {
        return _currentTenant.Id.HasValue 
            ? _currentTenant.Id.Value.ToString() 
            : HostPrefix;
    }
}

