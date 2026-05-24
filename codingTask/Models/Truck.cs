using System.ComponentModel.DataAnnotations;
using codingTask.Common;
using codingTask.Enums;

namespace codingTask.Models
{
    public class Truck : IId
    {
        [Required]
        [RegularExpression("^[A-Za-z0-9]*$")]
        public string Id { get; set; } = default!;

        [Required]
        public string Name { get; set; } = default!;

        public string? Description { get; set; }

        public TruckStatus Status { get; set; } = TruckStatus.OutOfService;
    }
}