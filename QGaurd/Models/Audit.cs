namespace QGaurd.Models
{
    public class Audit
    {
        public Guid AuditId { get; set; }

        public string AuditCode { get; set; } = string.Empty;

        public string AuditName { get; set; } = string.Empty;

        public AuditType AuditType { get; set; }

        public string Department { get; set; } = string.Empty;

        public string ProjectName { get; set; } = string.Empty;

        public Guid AuditorId { get; set; }

        public string AuditorName { get; set; } = string.Empty;

        public DateTimeOffset PlannedDate { get; set; }

        public DateTimeOffset DueDate { get; set; }

        public RiskLevel RiskLevel { get; set; }

        public decimal? ComplianceScore { get; set; }

        public AuditStatus Status { get; set; } = AuditStatus.Draft;

        public string? Remarks { get; set; }

        public string CreatedBy { get; set; } = string.Empty;

        public DateTimeOffset CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTimeOffset? ModifiedDate { get; set; }
    }
}
