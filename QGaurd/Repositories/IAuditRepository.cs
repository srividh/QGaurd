using QGaurd.Models;

namespace QGaurd.Repositories
{
    public interface IAuditRepository
    {
        Task<IReadOnlyCollection<Audit>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Audit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Audit?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Audit>> GetByStatusAsync(AuditStatus status, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Audit>> GetByRiskLevelAsync(RiskLevel riskLevel, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Audit>> GetPendingAsync(CancellationToken cancellationToken = default);

        Task<AuditDashboardMetrics> GetDashboardMetricsAsync(CancellationToken cancellationToken = default);

        Task<bool> AuditCodeExistsAsync(string auditCode, Guid? excludingAuditId = null, CancellationToken cancellationToken = default);

        Task AddAsync(Audit audit, CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        void Remove(Audit audit);
    }

    public sealed class AuditDashboardMetrics
    {
        public int TotalAudits { get; init; }

        public int OpenAudits { get; init; }

        public int ClosedAudits { get; init; }

        public int HighRiskFindings { get; init; }

        public decimal ComplianceScore { get; init; }
    }
}
