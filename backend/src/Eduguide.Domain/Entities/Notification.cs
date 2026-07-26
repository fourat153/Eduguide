namespace Eduguide.Domain.Entities;

public class Notification
{
    public int Id { get; set; }

    // entity_id / entity_type form a polymorphic reference (no FK constraint).
    public int? EntityId { get; set; }
    public string? EntityType { get; set; }
    public DateOnly CreatedOn { get; set; }

    public ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();
}
