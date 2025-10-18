using Qoad.LoyaltyManager.Abstractions.Interfaces;
using Volo.Abp.EntityFrameworkCore;

namespace Qoad.LoyaltyManager.Abstractions.Implementations;

public class CacheQueryBuilderCreator<TContext> : ICacheQueryBuilderCreator<TContext>
    where TContext : IEfCoreDbContext
{
    private readonly IDbContextProvider<TContext> _dbContextProvider;

    public CacheQueryBuilderCreator(IDbContextProvider<TContext> dbContextProvider)
    {
        _dbContextProvider = dbContextProvider ?? throw new ArgumentNullException(nameof(dbContextProvider));
    }

    public async Task<TContext> GetDbContextAsync()
    {
        return await _dbContextProvider.GetDbContextAsync();
    }

    public async Task<IQueryable<TEntity>> CreateQueryable<TEntity>() where TEntity : class
    {
        var dbContext = await _dbContextProvider.GetDbContextAsync();
        return dbContext.Set<TEntity>().AsQueryable();
    }
}
