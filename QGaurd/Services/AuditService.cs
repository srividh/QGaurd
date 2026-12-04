using QGaurd.Contracts;
using QGaurd.Models;
using QGaurd.Repositories;

namespace QGaurd.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _auditRepository;

        public AuditService(IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }

        public async Task<IReadOnlyCollection<AuditResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return (await _auditRepository.GetAllAsync(cancellationToken)).Select(ToResponse).ToArray();
        }

        public async Task<AuditResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var audit = await _auditRepository.GetByIdAsync(id, cancellationToken);
            return audit is null ? null : ToResponse(audit);
        }

        public async Task<AuditResponse> CreateAsync(CreateAuditRequest request, CancellationToken cancellationToken = default)
        {
            ValidateAuditFields(request.AuditType, request.RiskLevel, request.AuditorId, request.PlannedDate, request.DueDate);
            var auditCode = request.AuditCode.Trim();
            if (await _auditRepository.AuditCodeExistsAsync(auditCode, cancellationToken: cancellationToken))
            {
                throw new AuditConflictException($"An audit with code '{auditCode}' already exists.");
            }

            var audit = new Audit
            {
                AuditId = Guid.NewGuid(),
                AuditCode = auditCode,
                AuditName = request.AuditName.Trim(),
                AuditType = request.AuditType,
                Department = request.Department.Trim(),
                ProjectName = request.ProjectName.Trim(),
                AuditorId = request.AuditorId,
                AuditorName = request.AuditorName.Trim(),
                PlannedDate = request.PlannedDate,
                DueDate = request.DueDate,
                RiskLevel = request.RiskLevel,
                ComplianceScore = request.ComplianceScore,
                Status = AuditStatus.Draft,
                Remarks = NormalizeOptionalText(request.Remarks),
                CreatedBy = request.CreatedBy.Trim(),
                CreatedDate = DateTimeOffset.UtcNow
            };

            await _auditRepository.AddAsync(audit, cancellationToken);
            await _auditRepository.SaveChangesAsync(cancellationToken);
            return ToResponse(audit);
        }

        public async Task<AuditResponse?> UpdateAsync(Guid id, UpdateAuditRequest request, CancellationToken cancellationToken = default)
        {
            ValidateAuditFields(request.AuditType, request.RiskLevel, request.AuditorId, request.PlannedDate, request.DueDate);
            var audit = await _auditRepository.GetByIdForUpdateAsync(id, cancellationToken);
            if (audit is null)
            {
                return null;
            }

            var auditCode = request.AuditCode.Trim();
            if (await _auditRepository.AuditCodeExistsAsync(auditCode, id, cancellationToken))
            {
                throw new AuditConflictException($"An audit with code '{auditCode}' already exists.");
            }

            audit.AuditCode = auditCode;
            audit.AuditName = request.AuditName.Trim();
            audit.AuditType = request.AuditType;
            audit.Department = request.Department.Trim();
            audit.ProjectName = request.ProjectName.Trim();
            audit.AuditorId = request.AuditorId;
            audit.AuditorName = request.AuditorName.Trim();
            audit.PlannedDate = request.PlannedDate;
            audit.DueDate = request.DueDate;
            audit.RiskLevel = request.RiskLevel;
            audit.ComplianceScore = request.ComplianceScore;
            audit.Remarks = NormalizeOptionalText(request.Remarks);
            audit.ModifiedBy = request.ModifiedBy.Trim();
            audit.ModifiedDate = DateTimeOffset.UtcNow;

            await _auditRepository.SaveChangesAsync(cancellationToken);
            return ToResponse(audit);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var audit = await _auditRepository.GetByIdForUpdateAsync(id, cancellationToken);
            if (audit is null)
            {
                return false;
            }

            _auditRepository.Remove(audit);
            await _auditRepository.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<IReadOnlyCollection<AuditResponse>> GetByStatusAsync(AuditStatus status, CancellationToken cancellationToken = default)
        {
            EnsureDefined(status, nameof(status));
            return (await _auditRepository.GetByStatusAsync(status, cancellationToken)).Select(ToResponse).ToArray();
        }

        public async Task<IReadOnlyCollection<AuditResponse>> GetByRiskLevelAsync(RiskLevel riskLevel, CancellationToken cancellationToken = default)
        {
            EnsureDefined(riskLevel, nameof(riskLevel));
            return (await _auditRepository.GetByRiskLevelAsync(riskLevel, cancellationToken)).Select(ToResponse).ToArray();
        }

        public async Task<AuditDashboardResponse> GetDashboardAsync(CancellationToken cancellationToken = default)
        {
            var metrics = await _auditRepository.GetDashboardMetricsAsync(cancellationToken);
            return new AuditDashboardResponse
            {
                TotalAudits = metrics.TotalAudits,
                OpenAudits = metrics.OpenAudits,
                ClosedAudits = metrics.ClosedAudits,
                HighRiskFindings = metrics.HighRiskFindings,
                ComplianceScore = metrics.ComplianceScore
            };
        }

        public async Task<IReadOnlyCollection<AuditResponse>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            return (await _auditRepository.GetPendingAsync(cancellationToken)).Select(ToResponse).ToArray();
        }

        public Task<AuditResponse?> SubmitAsync(Guid id, AuditActionRequest request, CancellationToken cancellationToken = default)
        {
            return ChangeStatusAsync(id, AuditStatus.Submitted, request, cancellationToken);
        }

        public Task<AuditResponse?> ApproveAsync(Guid id, AuditActionRequest request, CancellationToken cancellationToken = default)
        {
            return ChangeStatusAsync(id, AuditStatus.Approved, request, cancellationToken);
        }

        public Task<AuditResponse?> RejectAsync(Guid id, AuditActionRequest request, CancellationToken cancellationToken = default)
        {
            return ChangeStatusAsync(id, AuditStatus.Rejected, request, cancellationToken);
        }

        private async Task<AuditResponse?> ChangeStatusAsync(Guid id, AuditStatus targetStatus, AuditActionRequest request, CancellationToken cancellationToken)
        {
            var audit = await _auditRepository.GetByIdForUpdateAsync(id, cancellationToken);
            if (audit is null)
            {
                return null;
            }

            var isAllowed = targetStatus switch
            {
                AuditStatus.Submitted => audit.Status is AuditStatus.Draft or AuditStatus.Rejected,
                AuditStatus.Approved or AuditStatus.Rejected => audit.Status == AuditStatus.Submitted,
                _ => false
            };
            if (!isAllowed)
            {
                throw new AuditWorkflowException($"The status transition from {audit.Status} to {targetStatus} is not allowed.");
            }

            if (targetStatus == AuditStatus.Rejected && string.IsNullOrWhiteSpace(request.Remarks))
            {
                throw new AuditWorkflowException("Remarks are required when rejecting an audit.");
            }

            audit.Status = targetStatus;
            audit.ModifiedBy = request.ModifiedBy.Trim();
            audit.ModifiedDate = DateTimeOffset.UtcNow;
            if (!string.IsNullOrWhiteSpace(request.Remarks))
            {
                audit.Remarks = request.Remarks.Trim();
            }

            await _auditRepository.SaveChangesAsync(cancellationToken);
            return ToResponse(audit);
        }

        private static void ValidateAuditFields(AuditType auditType, RiskLevel riskLevel, Guid auditorId, DateTimeOffset plannedDate, DateTimeOffset dueDate)
        {
            EnsureDefined(auditType, nameof(auditType));
            EnsureDefined(riskLevel, nameof(riskLevel));
            if (auditorId == Guid.Empty)
            {
                throw new AuditValidationException("AuditorId must be a non-empty GUID.");
            }

            if (plannedDate > dueDate)
            {
                throw new AuditValidationException("PlannedDate must be on or before DueDate.");
            }
        }

        private static void EnsureDefined<TEnum>(TEnum value, string fieldName)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(value))
            {
                throw new AuditValidationException($"A valid {fieldName} value is required.");
            }
        }

        private static string? NormalizeOptionalText(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static AuditResponse ToResponse(Audit audit)
        {
            return new AuditResponse
            {
                AuditId = audit.AuditId,
                AuditCode = audit.AuditCode,
                AuditName = audit.AuditName,
                AuditType = audit.AuditType,
                Department = audit.Department,
                ProjectName = audit.ProjectName,
                AuditorId = audit.AuditorId,
                AuditorName = audit.AuditorName,
                PlannedDate = audit.PlannedDate,
                DueDate = audit.DueDate,
                RiskLevel = audit.RiskLevel,
                ComplianceScore = audit.ComplianceScore,
                Status = audit.Status,
                Remarks = audit.Remarks,
                CreatedBy = audit.CreatedBy,
                CreatedDate = audit.CreatedDate,
                ModifiedBy = audit.ModifiedBy,
                ModifiedDate = audit.ModifiedDate
            };
        }
    }

    public sealed class AuditConflictException : Exception
    {
        public AuditConflictException(string message) : base(message) { }
    }

    public sealed class AuditValidationException : Exception
    {
        public AuditValidationException(string message) : base(message) { }
    }

    public sealed class AuditWorkflowException : Exception
    {
        public AuditWorkflowException(string message) : base(message) { }
    }
}
