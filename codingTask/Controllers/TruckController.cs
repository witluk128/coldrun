using codingTask.DTO;
using codingTask.Enums;
using codingTask.Models;
using codingTask.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace codingTask.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TruckController : BaseContoller<TruckDTO, Truck>
{
    private readonly Dictionary<TruckStatus, TruckStatus> _lookup = new()
    {
        {TruckStatus.OutOfService, TruckStatus.Loading},
        {TruckStatus.Loading, TruckStatus.ToJob},
        {TruckStatus.ToJob, TruckStatus.AtJob },
        {TruckStatus.AtJob, TruckStatus.Returning },
        {TruckStatus.Returning, TruckStatus.Loading }
    };


    public TruckController(IService<TruckDTO, Truck> service, ILogger<TruckController> logger) : base(service, logger)
    {
    }

    protected override string Name => "Truck";

    protected async Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>> Execute(
        string id,
        Func<TruckDTO, Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>>> fun,
        CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest(id);
        }

        var item = await _service.GetByIdAsync(id, token);
        if (item is null)
        {
            return TypedResults.NotFound();
        }

        return await fun(item);
    }

    #region endpoints
    [HttpGet("{id:regex(^[[a-zA-Z0-9]]*$)}")]
    public override Task<Results<Ok<TruckDTO>, NotFound, BadRequest<ProblemDetails>>> GetByIdAsync(string id, CancellationToken token = default)
    {
        return base.GetByIdAsync(id, token);
    }

    public override async Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>> PutAsync(string id, TruckDTO dto, CancellationToken token = default)
        => await Execute(id, async item =>
            {
                if (dto.Status != TruckStatus.OutOfService && _lookup[item.Status] != dto.Status)
                {
                    return TypedResults.BadRequest(new ProblemDetails
                    {
                        Title = "Invalid status",
                        Detail = $"Status: {dto.Status} is not allowed after: {item.Status}"
                    });
                }

                return await base.PutAsync(id, dto, token);

            }, token);

    [Authorize]
    [HttpPut("{id:regex(^[[a-zA-Z0-9]]*$)}/status/{status:TruckStatusEnum}")]
    public async Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>> ChangeStatusAsync(string id, TruckStatus status, CancellationToken token = default)
        => await Execute(id, async item =>
        {
            if (item.Status == status)
            {
                return TypedResults.NoContent();
            }

            if (status != TruckStatus.OutOfService && _lookup[item.Status] != status)
            {
                return TypedResults.BadRequest(new ProblemDetails
                {
                    Title = "Invalid status",
                    Detail = $"Status: {status} is not allowed after: {item.Status}"
                });
            }

            item = item with { Status = status };

            return await base.PutAsync(id, item, token);

        }, token);

    [Authorize]
    [HttpPut("{id:regex(^[[a-zA-Z0-9]]*$)}/status/next")]
    public async Task<Results<NoContent, NotFound, BadRequest<ProblemDetails>>> NextStatusAsync(string id, CancellationToken token = default)
        => await Execute(id, async item =>
            {
                item = item with { Status = _lookup[item.Status] };

                return await base.PutAsync(id, item, token);
            }, token);
    #endregion
}
