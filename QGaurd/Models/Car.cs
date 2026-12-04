namespace QGaurd.Models
{
    public class Car
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public CarSeverity Severity { get; set; }

        public string Plant { get; set; } = string.Empty;

        public string Line { get; set; } = string.Empty;

        public string PartNumber { get; set; } = string.Empty;

        public DateTimeOffset DueDate { get; set; }

        public string OwnerName { get; set; } = string.Empty;

        public string ApproverName { get; set; } = string.Empty;

        public string? ContainmentAction { get; set; }

        public string? RootCause { get; set; }

        public string? CorrectiveAction { get; set; }

        public string? VerificationNotes { get; set; }

        public CarStatus Status { get; set; } = CarStatus.Draft;

        public DateTimeOffset CreatedAtUtc { get; set; }

        public DateTimeOffset? UpdatedAtUtc { get; set; }
    }
}
