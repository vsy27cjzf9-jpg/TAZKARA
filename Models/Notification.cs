using System.ComponentModel.DataAnnotations;
using Tazkara.Models.Enums;

namespace Tazkara.Models
{
    public abstract class Notification
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [MaxLength(1000)]
        public string Message { get; private set; }
            = string.Empty;

        public NotificationStatus Status { get; private set; }
            = NotificationStatus.Pending;

        public DateTimeOffset CreatedAt { get; private set; }
            = DateTimeOffset.UtcNow;

        public DateTimeOffset? SentAt { get; private set; }

        public Guid UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;

        protected abstract string BuildMessage(string eventTitle);

        public void SimulateSend(string eventTitle)
        {
            if (Status == NotificationStatus.Sent)
                throw new InvalidOperationException(
                    "Notification already sent.");

            Message = BuildMessage(eventTitle);
            Status = NotificationStatus.Sent;
            SentAt = DateTimeOffset.UtcNow;
        }
    }
}