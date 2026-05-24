using System.Linq.Expressions;

namespace codingTask.Repos;

public interface IRepository<TEntity>
where TEntity : class
{
    ValueTask<IEnumerable<TEntity>> GetListAsync(Expression<Func<TEntity, bool>>? fun, Expression<Func<TEntity, object>>? sort, bool sortOrder, CancellationToken token);

    ValueTask<TEntity?> GetByIdAsync(string id, CancellationToken token);

    ValueTask<bool> CreateAsync(TEntity item, CancellationToken token);

    ValueTask<bool> UpdateAsync(string id, TEntity item, CancellationToken token);

    ValueTask<bool> DeleteAsync(string id, CancellationToken token);
}
