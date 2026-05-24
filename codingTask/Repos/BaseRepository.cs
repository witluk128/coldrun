using System.Linq.Expressions;
using codingTask.Common;
using codingTask.Data;
using Microsoft.EntityFrameworkCore;

namespace codingTask.Repos;

public abstract class BaseRepository<TEntity>(IDbContextFactory<AppDbContext> factory) : IRepository<TEntity>
where TEntity : class, IId
{
    #region IRepository
    async ValueTask<IEnumerable<TEntity>> IRepository<TEntity>.GetListAsync(Expression<Func<TEntity, bool>>? fun, Expression<Func<TEntity, object>>? sort, bool sortOrder, CancellationToken token)
    {
        using var ctx = await factory.CreateDbContextAsync(token);

        IQueryable<TEntity> result = ctx.Set<TEntity>();

        if (fun != null)
        {
            result = result.Where(fun);
        }

        if (sort != null)
        {
            result = sortOrder
                ? result.OrderBy(sort)
                : result.OrderByDescending(sort);
        }

        return await result.ToListAsync(token);
    }

    async ValueTask<TEntity?> IRepository<TEntity>.GetByIdAsync(string id, CancellationToken token)
    {
        using var ctx = await factory.CreateDbContextAsync(token);

        return await ctx.Set<TEntity>()
            .FindAsync(id);
    }


    async ValueTask<bool> IRepository<TEntity>.CreateAsync(TEntity item, CancellationToken token)
    {
        using var ctx = await factory.CreateDbContextAsync(token);

        try
        {
            await ctx.Set<TEntity>().AddAsync(item, token);
            await ctx.SaveChangesAsync(token);

            return true;
        }
        // catch only duplicate id
        catch (DbUpdateException ex) when (ex.InnerException is not null && ex.InnerException.Message.Contains("Violation of PRIMARY KEY"))
        {
            // to Log
            return false;
        }
    }

    async ValueTask<bool> IRepository<TEntity>.UpdateAsync(string id, TEntity item, CancellationToken token)
    {
        using var ctx = await factory.CreateDbContextAsync(token);

        var exists = await ctx.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, token) is not null;

        if (!exists)
        {
            return false;
        }

        ctx.Entry(item).State = EntityState.Modified;

        await ctx.SaveChangesAsync(token);
        return true;
    }

    async ValueTask<bool> IRepository<TEntity>.DeleteAsync(string id, CancellationToken token)
    {
        using var ctx = await factory.CreateDbContextAsync(token);

        var item = await ctx.Set<TEntity>()
            .FindAsync([id], token);

        if (item is null)
        {
            return false;
        }

        ctx.Set<TEntity>().Remove(item);

        await ctx.SaveChangesAsync(token);
        return true;
    }
    #endregion
}
