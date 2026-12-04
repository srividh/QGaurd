using System.ComponentModel.DataAnnotations;

namespace QGaurd.Contracts
{
    public class CreateCarRequest
    {
        [Required]
        [MaxLength(32)]
        public string Vin { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string RegistrationNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string OwnerName { get; set; } = string.Empty;
    }
}
