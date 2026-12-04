using System.ComponentModel.DataAnnotations;
using QGaurd.Models;

namespace QGaurd.Contracts
{
    public class CreateAuditRequest
    {
        [Required, StringLength(50)]
        public string AuditCode { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string AuditName { get; set; } = string.Empty;

        [EnumDataType(typeof(AuditType))]
        public AuditType AuditType { get; set; }

        [Required, StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string ProjectName { get; set; } = string.Empty;

        public Guid AuditorId { get; set; }

        [Required, StringLength(150)]
        public string AuditorName { get; set; } = string.Empty;

        public DateTimeOffset PlannedDate { get; set; }

        public DateTimeOffset DueDate { get; set; }

        [EnumDataType(typeof(RiskLevel))]
        public RiskLevel RiskLevel { get; set; }

        [Range(typeof(decimal), "0", "100")]
        public decimal? ComplianceScore { get; set; }

        [StringLength(2000)]
        public string? Remarks { get; set; }

        [Required, StringLength(150)]
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class UpdateAuditRequest
    {
        [Required, StringLength(50)]
        public string AuditCode { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string AuditName { get; set; } = string.Empty;

        [EnumDataType(typeof(AuditType))]
        public AuditType AuditType { get; set; }

        [Required, StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string ProjectName { get; set; } = string.Empty;

        public Guid AuditorId { get; set; }

        [Required, StringLength(150)]
        public string AuditorName { get; set; } = string.Empty;

        public DateTimeOffset PlannedDate { get; set; }

        public DateTimeOffset DueDate { get; set; }

        [EnumDataType(typeof(RiskLevel))]
        public RiskLevel RiskLevel { get; set; }

        [Range(typeof(decimal), "0", "100")]
        public decimal? ComplianceScore { get; set; }

        [StringLength(2000)]
        public string? Remarks { get; set; }

        [Required, StringLength(150)]
        public string ModifiedBy { get; set; } = string.Empty;
    }

    public class AuditActionRequest
    {
        [Required, StringLength(150)]
        public string ModifiedBy { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Remarks { get; set; }
    }

    public class AuditResponse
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

        public AuditStatus Status { get; set; }

        public string? Remarks { get; set; }

        public string CreatedBy { get; set; } = string.Empty;

        public DateTimeOffset CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTimeOffset? ModifiedDate { get; set; }
    }

    public class AuditDashboardResponse
    {
        public int TotalAudits { get; set; }

        public int OpenAudits { get; set; }

        public int ClosedAudits { get; set; }

        public int HighRiskFindings { get; set; }

        public decimal ComplianceScore { get; set; }
    }
}
