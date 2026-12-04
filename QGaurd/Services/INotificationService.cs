using QGaurd.Contracts;

namespace QGaurd.Services
{
    public interface INotificationService
    {
        Task<IReadOnlyCollection<NotificationResponse>> GetByRecipientAsync(Guid recipientId, bool unreadOnly = false, CancellationToken cancellationToken = default);

        Task<NotificationResponse?> GetByIdAsync(Guid notificationId, CancellationToken cancellationToken = default);

        Task<NotificationResponse> CreateAsync(CreateNotificationRequest request, CancellationToken cancellationToken = default);

        Task<int?> GetUnreadCountAsync(Guid recipientId, CancellationToken cancellationToken = default);

        Task<bool> MarkAsReadAsync(Guid notificationId, Guid recipientId, CancellationToken cancellationToken = default);

        Task<int> MarkAllAsReadAsync(Guid recipientId, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(Guid notificationId, Guid recipientId, CancellationToken cancellationToken = default);
    }
}
