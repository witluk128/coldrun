using System.Linq.Expressions;
using AutoMapper;
using codingTask.Common;
using codingTask.Repos;

namespace codingTask.Services;

public abstract class BaseService<TDto, TEntity> : IService<TDto, TEntity>
where TEntity : class, IId
where TDto : class, IId
{
    protected readonly IRepository<TEntity> _repo;

    protected readonly IMapper _mapper;

    public BaseService(IRepository<TEntity> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    #region IService
    public virtual async ValueTask<IEnumerable<TDto>> GetListAsync(string? filter, string? sort, CancellationToken token)
    {
        var lst = await _repo.GetListAsync(Filter(filter), Sort(sort), SortOrder(sort), token);

        return _mapper.Map<IEnumerable<TDto>>(lst);
    }

    public async ValueTask<TDto?> GetByIdAsync(string id, CancellationToken token)
    {
        var item = await _repo.GetByIdAsync(id, token);
        return _mapper.Map<TDto>(item);
    }

    public virtual async ValueTask<bool> CreateAsync(TDto dto, CancellationToken token)
    {
        var item = _mapper.Map<TEntity>(dto);
        return await _repo.CreateAsync(item, token);
    }

    public virtual async ValueTask<bool> UpdateAsync(TDto dto, CancellationToken token)
    {
        var item = _mapper.Map<TEntity>(dto);
        return await _repo.UpdateAsync(item.Id, item, token);
    }

    public virtual async ValueTask<bool> DeleteAsync(string id, CancellationToken token)
        => await _repo.DeleteAsync(id, token);

    #endregion

    protected virtual Expression<Func<TEntity, bool>>? Filter(string? filter) => null;

    protected virtual Expression<Func<TEntity, object>>? Sort(string? sort) => null;

    private bool SortOrder(string? sort)
        => sort?.ToUpper().Contains("DESC") == true ? false : true;
}
