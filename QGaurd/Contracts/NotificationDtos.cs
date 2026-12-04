using System.ComponentModel.DataAnnotations;
using QGaurd.Models;

namespace QGaurd.Contracts
{
    public class CreateNotificationRequest
    {
        public Guid RecipientId { get; set; }

        [Required, StringLength(150)]
        public string RecipientName { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        [EnumDataType(typeof(NotificationType))]
        public NotificationType Type { get; set; } = NotificationType.Information;

        [StringLength(500)]
        public string? ActionUrl { get; set; }

        [Required, StringLength(150)]
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class MarkNotificationReadRequest
    {
        public Guid RecipientId { get; set; }
    }

    public class NotificationResponse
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

    public class UnreadNotificationCountResponse
    {
        public int UnreadCount { get; set; }
    }
}
