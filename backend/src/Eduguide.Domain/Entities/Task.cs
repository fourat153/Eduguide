namespace Eduguide.Domain.Entities;

public class Task
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Title { get; set; } = null!;
    public string? Instructions { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public ICollection<TaskSubmission> Submissions { get; set; } = new List<TaskSubmission>();
}
