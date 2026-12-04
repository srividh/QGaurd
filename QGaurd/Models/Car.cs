namespace QGaurd.Models
{
    public class Car
    {
        public Guid Id { get; set; }

        public string Vin { get; set; } = string.Empty;

        public string RegistrationNumber { get; set; } = string.Empty;

        public string OwnerName { get; set; } = string.Empty;

        public CarStatus Status { get; set; } = CarStatus.Registered;

        public DateTimeOffset CreatedAtUtc { get; set; }

        public DateTimeOffset? UpdatedAtUtc { get; set; }
    }
}
