namespace Qoad.LoyaltyManager.Abstractions.Interfaces;

public interface ICacheAppConfigurationAccessor
{
    string GetValue(string key);

    string GetValue(string key, string defaultValue);

    T GetValue<T>(string key, T defaultValue = default);

    /// <summary>
    /// Checks if caching is enabled.
    /// </summary>
    bool IsCachingEnabled();
}
