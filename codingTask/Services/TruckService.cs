using System.Linq.Expressions;
using System.Text.RegularExpressions;
using AutoMapper;
using codingTask.DTO;
using codingTask.Enums;
using codingTask.Models;
using codingTask.Repos;

namespace codingTask.Services;

public class TruckService : BaseService<TruckDTO, Truck>
{
    public TruckService(IRepository<Truck> repo, IMapper mapper) : base(repo, mapper)
    {
    }

    public override async ValueTask<bool> CreateAsync(TruckDTO dto, CancellationToken token)
    {
        if (await GetByIdAsync(dto.Id, token) is not null)
        {
            // Error: already exists
            return false;
        }

        return await base.CreateAsync(dto, token);
    }

    protected override Expression<Func<Truck, bool>>? Filter(string? filter)
    {
        if (string.IsNullOrWhiteSpace(filter))
        {
            return null;
        }

        var match = new Regex(@"(?<key>\w*)=(?<value>[^$]*)").Match(filter.ToLower());
        var value = match.Groups["value"].Value;

        return match.Groups["key"].Value switch
        {
            "name" => x => x.Name.StartsWith(value),
            "id" => x => x.Id == value,
            "status" =>
                Enum.TryParse(value, true, out TruckStatus status)
                    ? x => x.Status == status
                    : null,
            _ => null
        };
    }

    protected override Expression<Func<Truck, object>>? Sort(string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort))
        {
            return null;
        }

        var match = new Regex(@"^(?<sort>[^,]*)").Match(sort.ToLower());

        return match.Groups["sort"].Value switch
        {
            "name" => x => x.Name,
            "id" => x => x.Id,
            "status" => x => x.Status,
            _ => null
        };
    }
}