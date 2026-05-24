using System.ComponentModel.DataAnnotations;
using codingTask.Common;
using codingTask.Enums;

namespace codingTask.DTO;

public record TruckDTO : IId
{
    [MaxLength(50)]
    public required string Id { get; init; }

    [MaxLength(50)]
    public required string Name { get; init; }

    [MaxLength(255)]
    public string? Description { get; init; }

    public TruckStatus Status { get; init; }
}
