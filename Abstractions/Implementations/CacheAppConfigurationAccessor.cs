using Qoad.LoyaltyManager.Abstractions.Interfaces;
using Volo.Abp.DependencyInjection;

namespace Qoad.LoyaltyManager.Abstractions.Implementations;

public class CacheAppConfigurationAccessor : ICacheAppConfigurationAccessor , ITransientDependency
{
    private readonly IConfiguration _configuration;

    public CacheAppConfigurationAccessor(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    public string GetValue(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Configuration key cannot be null or empty.", nameof(key));

        return _configuration[key];
    }

    public string GetValue(string key, string defaultValue)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Configuration key cannot be null or empty.", nameof(key));

        return _configuration[key] ?? defaultValue;
    }

    public T GetValue<T>(string key, T defaultValue = default)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Configuration key cannot be null or empty.", nameof(key));

        var value = _configuration.GetValue<T>(key);
        return value == null || value.Equals(default(T)) ? defaultValue : value;
    }

    public bool IsCachingEnabled()
    {
        return _configuration.GetValue("Redis:IsEnabled", true);
    }
}
