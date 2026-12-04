using Microsoft.EntityFrameworkCore;
using QGaurd.Data;
using QGaurd.Models;

namespace QGaurd.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly QGaurdDbContext _dbContext;

        public NotificationRepository(QGaurdDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<Notification>> GetByRecipientAsync(Guid recipientId, bool unreadOnly = false, CancellationToken cancellationToken = default)
        {
            var notifications = _dbContext.Notifications
                .AsNoTracking()
                .Where(notification => notification.RecipientId == recipientId);
            if (unreadOnly)
            {
                notifications = notifications.Where(notification => !notification.IsRead);
            }

            return await notifications
                .OrderByDescending(notification => notification.CreatedAtUtc)
                .ToArrayAsync(cancellationToken);
        }

        public Task<Notification?> GetByIdAsync(Guid notificationId, CancellationToken cancellationToken = default)
        {
            return _dbContext.Notifications
                .FirstOrDefaultAsync(notification => notification.NotificationId == notificationId, cancellationToken);
        }

        public Task<int> GetUnreadCountAsync(Guid recipientId, CancellationToken cancellationToken = default)
        {
            return _dbContext.Notifications.CountAsync(
                notification => notification.RecipientId == recipientId && !notification.IsRead,
                cancellationToken);
        }

        public async Task AddAsync(Notification notification, CancellationToken cancellationToken = default)
        {
            await _dbContext.Notifications.AddAsync(notification, cancellationToken);
        }

        public async Task<int> MarkAllAsReadAsync(Guid recipientId, DateTimeOffset readAtUtc, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Notifications
                .Where(notification => notification.RecipientId == recipientId && !notification.IsRead)
                .ExecuteUpdateAsync(updates => updates
                    .SetProperty(notification => notification.IsRead, true)
                    .SetProperty(notification => notification.ReadAtUtc, readAtUtc), cancellationToken);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _dbContext.SaveChangesAsync(cancellationToken);
        }

        public void Remove(Notification notification)
        {
            _dbContext.Notifications.Remove(notification);
        }
    }
}
