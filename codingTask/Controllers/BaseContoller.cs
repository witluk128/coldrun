using codingTask.Common;
using codingTask.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace codingTask.Controllers;

public abstract class BaseContoller<TDto, TEntity> : ControllerBase
where TDto : IId
{
    protected readonly IService<TDto, TEntity> _service;

    protected readonly ILogger _logger;

    protected BaseContoller(IService<TDto, TEntity> service, ILogger<BaseContoller<TDto, TEntity>> logger)
    {
        _service = service;
        _logger = logger;
    }

    protected abstract string Name { get; }

    protected BadRequest<ProblemDetails> BadRequest(string id) =>
        TypedResults.BadRequest(new ProblemDetails
        {
            Title = "Invalid ID",
            Detail = $"{Name} ID cannot be null or empty"
        });

    private async Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>> Execute(string id, Func<ValueTask<bool>> fun)
        => string.IsNullOrWhiteSpace(id)
            ? BadRequest(id)
            : await fun()
                ? TypedResults.NoContent()
                : TypedResults.NotFound();

    #region endpoints
    [HttpGet()]
    public async Task<IEnumerable<TDto>> GetAllAsync(CancellationToken token = default)
    {
        return await _service.GetListAsync(null, null, token);
    }

    [HttpGet("{filter}/{sort?}")]
    public async Task<IEnumerable<TDto>> GetListAsync(string? filter = null, string? sort = null, CancellationToken token = default)
        => await _service.GetListAsync(filter, sort, token);

    public virtual async Task<Results<Ok<TDto>, NotFound, BadRequest<ProblemDetails>>> GetByIdAsync(string id, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest(id);
        }

        var item = await _service.GetByIdAsync(id, token);

        return item is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(item);
    }

    [Authorize]
    [HttpPost()]
    public virtual async Task<Results<Created, Conflict<ProblemDetails>, BadRequest<ProblemDetails>>> PostAsync(TDto dto, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Id))
        {
            return BadRequest(dto.Id);
        }

        var created = await _service.CreateAsync(dto, token);

        return created
            ? TypedResults.Created()
            : TypedResults.Conflict(new ProblemDetails
            {
                Title = "Item already exists",
                Detail = $"{Name} with ID={dto.Id} aready exists"
            });
    }

    [Authorize]
    [HttpPut("{id}")]
    public virtual async Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>> PutAsync(string id, TDto dto, CancellationToken token = default)
        => await Execute(dto.Id, () => _service.UpdateAsync(dto, token));

    [Authorize]
    [HttpDelete("{id}")]
    public virtual async Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>> DeleteAsync(string id, CancellationToken token = default)
        => await Execute(id, () => _service.DeleteAsync(id, token));
    #endregion
}
