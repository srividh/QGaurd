using System.ComponentModel.DataAnnotations;
using QGaurd.Models;

namespace QGaurd.Contracts
{
    public class UpdateCarStatusRequest
    {
        [Required]
        public CarStatus Status { get; set; }
    }
}
