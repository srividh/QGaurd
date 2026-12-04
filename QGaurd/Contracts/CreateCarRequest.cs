using System.ComponentModel.DataAnnotations;
using QGaurd.Models;

namespace QGaurd.Contracts
{
    public class CreateCarRequest
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [EnumDataType(typeof(CarSeverity))]
        public CarSeverity? Severity { get; set; }

        [Required]
        [MaxLength(100)]
        public string Plant { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Line { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PartNumber { get; set; } = string.Empty;

        [Required]
        public DateTimeOffset? DueDate { get; set; }

        [Required]
        [MaxLength(100)]
        public string OwnerName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ApproverName { get; set; } = string.Empty;
    }
}
