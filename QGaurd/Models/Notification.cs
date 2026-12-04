namespace QGaurd.Models
{
    public enum NotificationType
    {
        Information,
        Success,
        Warning,
        Error
    }

    public class Notification
    {
        public Guid NotificationId { get; set; }

        public Guid RecipientId { get; set; }

        public string RecipientName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public NotificationType Type { get; set; }

        public string? ActionUrl { get; set; }

        public bool IsRead { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; }

        public DateTimeOffset? ReadAtUtc { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
    }
}
