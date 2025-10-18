using Volo.Abp.EntityFrameworkCore;

namespace Qoad.LoyaltyManager.Abstractions.Interfaces;

public interface ICacheQueryBuilderCreator<TContext>
    where TContext : IEfCoreDbContext
{
    Task<IQueryable<TEntity>> CreateQueryable<TEntity>() where TEntity : class;

    Task<TContext> GetDbContextAsync();
}
