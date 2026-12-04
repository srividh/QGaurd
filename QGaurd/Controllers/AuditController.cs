using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QGaurd.Contracts;
using QGaurd.Models;
using QGaurd.Services;

namespace QGaurd.Controllers
{
    [Route("api/audits")]
    [ApiController]
    [Produces("application/json")]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpGet]
        [EndpointSummary("List audits")]
        [EndpointDescription("Returns all audits, ordered by creation date with the newest first.")]
        [ProducesResponseType(typeof(IReadOnlyCollection<AuditResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _auditService.GetAllAsync(cancellationToken));
        }

        [HttpGet("{id:guid}")]
        [EndpointSummary("Get an audit")]
        [ProducesResponseType(typeof(AuditResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var audit = await _auditService.GetByIdAsync(id, cancellationToken);
            return audit is null ? NotFound() : Ok(audit);
        }

        [HttpPost]
        [EndpointSummary("Create an audit")]
        [EndpointDescription("Creates a new audit in Draft status. AuditCode must be unique.")]
        [ProducesResponseType(typeof(AuditResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(CreateAuditRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var audit = await _auditService.CreateAsync(request, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { id = audit.AuditId }, audit);
            }
            catch (AuditConflictException exception)
            {
                return Conflict(CreateProblem(StatusCodes.Status409Conflict, "Duplicate audit code", exception.Message));
            }
            catch (AuditValidationException exception)
            {
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, "Invalid audit", exception.Message));
            }
        }

        [HttpPut("{id:guid}")]
        [EndpointSummary("Update an audit")]
        [ProducesResponseType(typeof(AuditResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(Guid id, UpdateAuditRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var audit = await _auditService.UpdateAsync(id, request, cancellationToken);
                return audit is null ? NotFound() : Ok(audit);
            }
            catch (AuditConflictException exception)
            {
                return Conflict(CreateProblem(StatusCodes.Status409Conflict, "Duplicate audit code", exception.Message));
            }
            catch (AuditValidationException exception)
            {
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, "Invalid audit", exception.Message));
            }
        }

        [HttpDelete("{id:guid}")]
        [EndpointSummary("Delete an audit")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _auditService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }

        [HttpGet("status/{status}")]
        [EndpointSummary("Filter audits by status")]
        [ProducesResponseType(typeof(IReadOnlyCollection<AuditResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByStatus(AuditStatus status, CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _auditService.GetByStatusAsync(status, cancellationToken));
            }
            catch (AuditValidationException exception)
            {
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, "Invalid status", exception.Message));
            }
        }

        [HttpGet("risk/{riskLevel}")]
        [EndpointSummary("Filter audits by risk level")]
        [ProducesResponseType(typeof(IReadOnlyCollection<AuditResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByRiskLevel(RiskLevel riskLevel, CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _auditService.GetByRiskLevelAsync(riskLevel, cancellationToken));
            }
            catch (AuditValidationException exception)
            {
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, "Invalid risk level", exception.Message));
            }
        }

        [HttpGet("dashboard")]
        [EndpointSummary("Get audit dashboard metrics")]
        [EndpointDescription("ComplianceScore is the average of recorded compliance scores, or zero when none are recorded. HighRiskFindings includes High and Critical risk audits.")]
        [ProducesResponseType(typeof(AuditDashboardResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
        {
            return Ok(await _auditService.GetDashboardAsync(cancellationToken));
        }

        [HttpGet("pending")]
        [EndpointSummary("Get audits pending review")]
        [EndpointDescription("Returns submitted audits awaiting approval or rejection, ordered by due date.")]
        [ProducesResponseType(typeof(IReadOnlyCollection<AuditResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
        {
            return Ok(await _auditService.GetPendingAsync(cancellationToken));
        }

        [HttpPost("{id:guid}/submit")]
        [EndpointSummary("Submit an audit for review")]
        [ProducesResponseType(typeof(AuditResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<IActionResult> Submit(Guid id, AuditActionRequest request, CancellationToken cancellationToken)
        {
            return ChangeStatusAsync(id, request, _auditService.SubmitAsync, cancellationToken);
        }

        [HttpPost("{id:guid}/approve")]
        [EndpointSummary("Approve a submitted audit")]
        [ProducesResponseType(typeof(AuditResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<IActionResult> Approve(Guid id, AuditActionRequest request, CancellationToken cancellationToken)
        {
            return ChangeStatusAsync(id, request, _auditService.ApproveAsync, cancellationToken);
        }

        [HttpPost("{id:guid}/reject")]
        [EndpointSummary("Reject a submitted audit")]
        [EndpointDescription("Remarks are required when rejecting an audit.")]
        [ProducesResponseType(typeof(AuditResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<IActionResult> Reject(Guid id, AuditActionRequest request, CancellationToken cancellationToken)
        {
            return ChangeStatusAsync(id, request, _auditService.RejectAsync, cancellationToken);
        }

        private async Task<IActionResult> ChangeStatusAsync(
            Guid id,
            AuditActionRequest request,
            Func<Guid, AuditActionRequest, CancellationToken, Task<AuditResponse?>> changeStatus,
            CancellationToken cancellationToken)
        {
            try
            {
                var audit = await changeStatus(id, request, cancellationToken);
                return audit is null ? NotFound() : Ok(audit);
            }
            catch (AuditWorkflowException exception)
            {
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, "Invalid audit workflow transition", exception.Message));
            }
        }

        private static ProblemDetails CreateProblem(int statusCode, string title, string detail)
        {
            return new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };
        }
    }
}
