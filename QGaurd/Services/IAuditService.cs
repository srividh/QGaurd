using QGaurd.Contracts;
using QGaurd.Models;

namespace QGaurd.Services
{
    public interface IAuditService
    {
        Task<IReadOnlyCollection<AuditResponse>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<AuditResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<AuditResponse> CreateAsync(CreateAuditRequest request, CancellationToken cancellationToken = default);

        Task<AuditResponse?> UpdateAsync(Guid id, UpdateAuditRequest request, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<AuditResponse>> GetByStatusAsync(AuditStatus status, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<AuditResponse>> GetByRiskLevelAsync(RiskLevel riskLevel, CancellationToken cancellationToken = default);

        Task<AuditDashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<AuditResponse>> GetPendingAsync(CancellationToken cancellationToken = default);

        Task<AuditResponse?> SubmitAsync(Guid id, AuditActionRequest request, CancellationToken cancellationToken = default);

        Task<AuditResponse?> ApproveAsync(Guid id, AuditActionRequest request, CancellationToken cancellationToken = default);

        Task<AuditResponse?> RejectAsync(Guid id, AuditActionRequest request, CancellationToken cancellationToken = default);
    }
}
