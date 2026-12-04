using Microsoft.EntityFrameworkCore;
using QGaurd.Data;
using QGaurd.Models;

namespace QGaurd.Repositories
{
    public class AuditRepository : IAuditRepository
    {
        private readonly QGaurdDbContext _dbContext;

        public AuditRepository(QGaurdDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<Audit>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Audits
                .AsNoTracking()
                .OrderByDescending(audit => audit.CreatedDate)
                .ToArrayAsync(cancellationToken);
        }

        public Task<Audit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbContext.Audits
                .AsNoTracking()
                .FirstOrDefaultAsync(audit => audit.AuditId == id, cancellationToken);
        }

        public Task<Audit?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbContext.Audits.FirstOrDefaultAsync(audit => audit.AuditId == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<Audit>> GetByStatusAsync(AuditStatus status, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Audits
                .AsNoTracking()
                .Where(audit => audit.Status == status)
                .OrderByDescending(audit => audit.CreatedDate)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Audit>> GetByRiskLevelAsync(RiskLevel riskLevel, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Audits
                .AsNoTracking()
                .Where(audit => audit.RiskLevel == riskLevel)
                .OrderByDescending(audit => audit.CreatedDate)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Audit>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Audits
                .AsNoTracking()
                .Where(audit => audit.Status == AuditStatus.Submitted)
                .OrderBy(audit => audit.DueDate)
                .ToArrayAsync(cancellationToken);
        }

        public async Task<AuditDashboardMetrics> GetDashboardMetricsAsync(CancellationToken cancellationToken = default)
        {
            var audits = _dbContext.Audits.AsNoTracking();
            var averageScore = await audits
                .Where(audit => audit.ComplianceScore.HasValue)
                .Select(audit => audit.ComplianceScore)
                .AverageAsync(cancellationToken);

            return new AuditDashboardMetrics
            {
                TotalAudits = await audits.CountAsync(cancellationToken),
                OpenAudits = await audits.CountAsync(audit => audit.Status != AuditStatus.Closed, cancellationToken),
                ClosedAudits = await audits.CountAsync(audit => audit.Status == AuditStatus.Closed, cancellationToken),
                HighRiskFindings = await audits.CountAsync(
                    audit => audit.RiskLevel == RiskLevel.High || audit.RiskLevel == RiskLevel.Critical,
                    cancellationToken),
                ComplianceScore = Math.Round(averageScore ?? 0m, 2)
            };
        }

        public Task<bool> AuditCodeExistsAsync(string auditCode, Guid? excludingAuditId = null, CancellationToken cancellationToken = default)
        {
            var audits = _dbContext.Audits.Where(audit => audit.AuditCode == auditCode);
            if (excludingAuditId.HasValue)
            {
                audits = audits.Where(audit => audit.AuditId != excludingAuditId.Value);
            }

            return audits.AnyAsync(cancellationToken);
        }

        public async Task AddAsync(Audit audit, CancellationToken cancellationToken = default)
        {
            await _dbContext.Audits.AddAsync(audit, cancellationToken);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _dbContext.SaveChangesAsync(cancellationToken);
        }

        public void Remove(Audit audit)
        {
            _dbContext.Audits.Remove(audit);
        }
    }
}
