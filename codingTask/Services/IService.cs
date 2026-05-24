namespace codingTask.Services;

public interface IService<TDto, TEntity>
{
    ValueTask<IEnumerable<TDto>> GetListAsync(string? filer, string? sort, CancellationToken token);

    ValueTask<TDto?> GetByIdAsync(string id, CancellationToken token);

    ValueTask<bool> CreateAsync(TDto dto, CancellationToken token);

    ValueTask<bool> UpdateAsync(TDto dto, CancellationToken token);

    ValueTask<bool> DeleteAsync(string id, CancellationToken token);
}
