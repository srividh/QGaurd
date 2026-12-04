using QGaurd.Contracts;
using QGaurd.Models;
using QGaurd.Repositories;

namespace QGaurd.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<IReadOnlyCollection<NotificationResponse>> GetByRecipientAsync(Guid recipientId, bool unreadOnly = false, CancellationToken cancellationToken = default)
        {
            EnsureRecipientId(recipientId);
            return (await _notificationRepository.GetByRecipientAsync(recipientId, unreadOnly, cancellationToken))
                .Select(ToResponse)
                .ToArray();
        }

        public async Task<NotificationResponse?> GetByIdAsync(Guid notificationId, CancellationToken cancellationToken = default)
        {
            EnsureNotificationId(notificationId);
            var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);
            return notification is null ? null : ToResponse(notification);
        }

        public async Task<NotificationResponse> CreateAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default)
        {
            EnsureRecipientId(request.RecipientId);
            if (!Enum.IsDefined(request.Type))
            {
                throw new NotificationValidationException("A valid notification type is required.");
            }

            var notification = new Notification
            {
                NotificationId = Guid.NewGuid(),
                RecipientId = request.RecipientId,
                RecipientName = request.RecipientName.Trim(),
                Title = request.Title.Trim(),
                Message = request.Message.Trim(),
                Type = request.Type,
                ActionUrl = NormalizeOptionalText(request.ActionUrl),
                IsRead = false,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                CreatedBy = request.CreatedBy.Trim()
            };

            await _notificationRepository.AddAsync(notification, cancellationToken);
            await _notificationRepository.SaveChangesAsync(cancellationToken);
            return ToResponse(notification);
        }

        public async Task<int?> GetUnreadCountAsync(Guid recipientId, CancellationToken cancellationToken = default)
        {
            EnsureRecipientId(recipientId);
            return await _notificationRepository.GetUnreadCountAsync(recipientId, cancellationToken);
        }

        public async Task<bool> MarkAsReadAsync(Guid notificationId, Guid recipientId, CancellationToken cancellationToken = default)
        {
            EnsureNotificationId(notificationId);
            EnsureRecipientId(recipientId);
            var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);
            if (notification is null || notification.RecipientId != recipientId)
            {
                return false;
            }

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAtUtc = DateTimeOffset.UtcNow;
                await _notificationRepository.SaveChangesAsync(cancellationToken);
            }

            return true;
        }

        public async Task<int> MarkAllAsReadAsync(Guid recipientId, CancellationToken cancellationToken = default)
        {
            EnsureRecipientId(recipientId);
            return await _notificationRepository.MarkAllAsReadAsync(recipientId, DateTimeOffset.UtcNow, cancellationToken);
        }

        public async Task<bool> DeleteAsync(Guid notificationId, Guid recipientId, CancellationToken cancellationToken = default)
        {
            EnsureNotificationId(notificationId);
            EnsureRecipientId(recipientId);
            var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);
            if (notification is null || notification.RecipientId != recipientId)
            {
                return false;
            }

            _notificationRepository.Remove(notification);
            await _notificationRepository.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static void EnsureRecipientId(Guid recipientId)
        {
            if (recipientId == Guid.Empty)
            {
                throw new NotificationValidationException("RecipientId must be a non-empty GUID.");
            }
        }

        private static void EnsureNotificationId(Guid notificationId)
        {
            if (notificationId == Guid.Empty)
            {
                throw new NotificationValidationException("NotificationId must be a non-empty GUID.");
            }
        }

        private static string? NormalizeOptionalText(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static NotificationResponse ToResponse(Notification notification)
        {
            return new NotificationResponse
            {
                NotificationId = notification.NotificationId,
                RecipientId = notification.RecipientId,
                RecipientName = notification.RecipientName,
                Title = notification.Title,
                Message = notification.Message,
                Type = notification.Type,
                ActionUrl = notification.ActionUrl,
                IsRead = notification.IsRead,
                CreatedAtUtc = notification.CreatedAtUtc,
                ReadAtUtc = notification.ReadAtUtc,
                CreatedBy = notification.CreatedBy
            };
        }
    }

    public sealed class NotificationValidationException : Exception
    {
        public NotificationValidationException(string message) : base(message) { }
    }
}
