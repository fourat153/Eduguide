using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

/// <summary>UNIQUE(user_id, lesson_id) — configured in DbContext.</summary>
public class Progress
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public int UserId { get; set; }
    public ProgressStatus Status { get; set; } = ProgressStatus.NotStarted;
    public DateOnly? DoneAt { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public User User { get; set; } = null!;
}
