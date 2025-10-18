namespace Qoad.LoyaltyManager;

/// <summary>
/// ABP module for multi-tenant distributed caching with Redis.
/// </summary>
[DependsOn(
    typeof(AbpCachingStackExchangeRedisModule)
)]
public class QoadDistributedCacheModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        var cacheOptions = configuration.GetSection(DistributedCacheOptions.SectionName).Get<DistributedCacheOptions>()
            ?? new DistributedCacheOptions();


        // Configure options
        context.Services.Configure<DistributedCacheOptions>(
            configuration.GetSection(DistributedCacheOptions.SectionName));

        context.Services.AddCacheInfrastructureServices();

        // Configure Redis distributed cache if enabled
        if (cacheOptions.IsEnabled && !string.IsNullOrWhiteSpace(cacheOptions.Configuration))
        {
            ConfigureRedisCache(context, cacheOptions);
        }
    }

    private void ConfigureRedisCache(ServiceConfigurationContext context, DistributedCacheOptions cacheOptions)
    {
        Configure<RedisCacheOptions>(options =>
        {
            if (cacheOptions.DatabaseId >= 0) // I will use the default logical schema which is 0 
            {
                options.ConfigurationOptions.DefaultDatabase = cacheOptions.DatabaseId;
            }

            options.InstanceName = cacheOptions.KeyPrefix + ":";

        });

        // Add Redis connection multiplexer as singleton for connection pooling
        context.Services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var configOptions = ConfigurationOptions.Parse(cacheOptions.Configuration);
            
            configOptions.AbortOnConnectFail = false;
            configOptions.ConnectRetry = 3;
            configOptions.ConnectTimeout = 5000;
            configOptions.SyncTimeout = 5000;
            configOptions.DefaultDatabase = cacheOptions.DatabaseId >= 0 ? cacheOptions.DatabaseId : 0;

            return ConnectionMultiplexer.Connect(configOptions);
        });
    }
}

