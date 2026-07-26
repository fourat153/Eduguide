using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

public class UserNotification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int NotificationId { get; set; }
    public NotificationStatus Status { get; set; } = NotificationStatus.NotSeen;

    public User User { get; set; } = null!;
    public Notification Notification { get; set; } = null!;
}
