namespace QGaurd.Models
{
    public enum AuditType
    {
        Internal,
        External,
        Supplier,
        Regulatory,
        Process
    }

    public enum RiskLevel
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum AuditStatus
    {
        Draft,
        Submitted,
        Approved,
        Rejected,
        InProgress,
        Closed
    }
}
