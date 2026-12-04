using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QGaurd.Contracts;
using QGaurd.Services;

namespace QGaurd.Controllers
{
    [Route("api/notifications")]
    [ApiController]
    [Produces("application/json")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet("recipient/{recipientId:guid}")]
        [EndpointSummary("List a recipient's notifications")]
        [EndpointDescription("Returns notifications newest first. Set unreadOnly=true to return only unread notifications.")]
        [ProducesResponseType(typeof(IReadOnlyCollection<NotificationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByRecipient(Guid recipientId, [FromQuery] bool unreadOnly = false, CancellationToken cancellationToken = default)
        {
            try
            {
                return Ok(await _notificationService.GetByRecipientAsync(recipientId, unreadOnly, cancellationToken));
            }
            catch (NotificationValidationException exception)
            {
                return BadRequest(CreateProblem(exception.Message));
            }
        }

        [HttpGet("{notificationId:guid}")]
        [EndpointSummary("Get a notification")]
        [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById(Guid notificationId, CancellationToken cancellationToken)
        {
            try
            {
                var notification = await _notificationService.GetByIdAsync(notificationId, cancellationToken);
                return notification is null ? NotFound() : Ok(notification);
            }
            catch (NotificationValidationException exception)
            {
                return BadRequest(CreateProblem(exception.Message));
            }
        }

        [HttpGet("recipient/{recipientId:guid}/unread-count")]
        [EndpointSummary("Get the unread notification count")]
        [ProducesResponseType(typeof(UnreadNotificationCountResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUnreadCount(Guid recipientId, CancellationToken cancellationToken)
        {
            try
            {
                var unreadCount = await _notificationService.GetUnreadCountAsync(recipientId, cancellationToken);
                return Ok(new UnreadNotificationCountResponse { UnreadCount = unreadCount!.Value });
            }
            catch (NotificationValidationException exception)
            {
                return BadRequest(CreateProblem(exception.Message));
            }
        }

        [HttpPost]
        [EndpointSummary("Create a notification")]
        [ProducesResponseType(typeof(NotificationResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(CreateNotificationRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var notification = await _notificationService.CreateAsync(request, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { notificationId = notification.NotificationId }, notification);
            }
            catch (NotificationValidationException exception)
            {
                return BadRequest(CreateProblem(exception.Message));
            }
        }

        [HttpPatch("{notificationId:guid}/read")]
        [EndpointSummary("Mark a notification as read")]
        [EndpointDescription("The notification is changed only when it belongs to the supplied recipient.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> MarkAsRead(Guid notificationId, MarkNotificationReadRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var updated = await _notificationService.MarkAsReadAsync(notificationId, request.RecipientId, cancellationToken);
                return updated ? NoContent() : NotFound();
            }
            catch (NotificationValidationException exception)
            {
                return BadRequest(CreateProblem(exception.Message));
            }
        }

        [HttpPost("recipient/{recipientId:guid}/read-all")]
        [EndpointSummary("Mark all recipient notifications as read")]
        [ProducesResponseType(typeof(MarkAllNotificationsReadResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> MarkAllAsRead(Guid recipientId, CancellationToken cancellationToken)
        {
            try
            {
                var updatedCount = await _notificationService.MarkAllAsReadAsync(recipientId, cancellationToken);
                return Ok(new MarkAllNotificationsReadResponse { UpdatedCount = updatedCount });
            }
            catch (NotificationValidationException exception)
            {
                return BadRequest(CreateProblem(exception.Message));
            }
        }

        [HttpDelete("{notificationId:guid}")]
        [EndpointSummary("Delete a recipient's notification")]
        [EndpointDescription("Deletes the notification only when it belongs to the supplied recipient.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(Guid notificationId, [FromQuery] Guid recipientId, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _notificationService.DeleteAsync(notificationId, recipientId, cancellationToken);
                return deleted ? NoContent() : NotFound();
            }
            catch (NotificationValidationException exception)
            {
                return BadRequest(CreateProblem(exception.Message));
            }
        }

        private static ProblemDetails CreateProblem(string detail)
        {
            return new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid notification request",
                Detail = detail
            };
        }
    }

    public class MarkAllNotificationsReadResponse
    {
        public int UpdatedCount { get; set; }
    }
}
