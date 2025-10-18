using Qoad.LoyaltyManager.Abstractions.Implementations;
using Qoad.LoyaltyManager.Abstractions.Interfaces;
using Qoad.LoyaltyManager.Services;

namespace Qoad.LoyaltyManager.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCacheInfrastructureServices(
        this IServiceCollection services)
    {
        services.AddTransient(typeof(ICacheQueryBuilderCreator<>), typeof(CacheQueryBuilderCreator<>));

        services.AddTransient<IDistributedCacheManager, DistributedCacheManager>();

        services.AddTransient<ICacheManager, DefaultCacheManager>();

        return services;
    }
}

