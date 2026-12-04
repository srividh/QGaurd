using System.ComponentModel.DataAnnotations;
using QGaurd.Models;

namespace QGaurd.Contracts
{
    public class UpdateCarStatusRequest
    {
        [Required]
        public CarStatus? Status { get; set; }

        [MaxLength(2000)]
        public string? ContainmentAction { get; set; }

        [MaxLength(2000)]
        public string? RootCause { get; set; }

        [MaxLength(2000)]
        public string? CorrectiveAction { get; set; }

        [MaxLength(2000)]
        public string? VerificationNotes { get; set; }
    }
}
