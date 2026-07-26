namespace Eduguide.Domain.Entities;

public class Comment
{
    public int Id { get; set; }
    public int UserId { get; set; }

    // entity_id / entity_type form a polymorphic reference (no FK constraint).
    public int? EntityId { get; set; }
    public string? EntityType { get; set; }
    public int? ParentId { get; set; }
    public string Content { get; set; } = null!;

    public User User { get; set; } = null!;
    public Comment? Parent { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
