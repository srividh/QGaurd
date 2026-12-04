using QGaurd.Models;

namespace QGaurd.Repositories
{
    public interface INotificationRepository
    {
        Task<IReadOnlyCollection<Notification>> GetByRecipientAsync(Guid recipientId, bool unreadOnly = false, CancellationToken cancellationToken = default);

        Task<Notification?> GetByIdAsync(Guid notificationId, CancellationToken cancellationToken = default);

        Task<int> GetUnreadCountAsync(Guid recipientId, CancellationToken cancellationToken = default);

        Task AddAsync(Notification notification, CancellationToken cancellationToken = default);

        Task<int> MarkAllAsReadAsync(Guid recipientId, DateTimeOffset readAtUtc, CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        void Remove(Notification notification);
    }
}
