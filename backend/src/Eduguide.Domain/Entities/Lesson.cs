using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

public class Lesson
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = null!;
    public string? Content { get; set; }
    public int? SortOrder { get; set; }
    public int? Duration { get; set; }
    public PreviewStatus IsPreview { get; set; } = PreviewStatus.IsNotPreview;

    public Course Course { get; set; } = null!;
    public ICollection<Eduguide.Domain.Entities.Task> Tasks { get; set; } = new List<Eduguide.Domain.Entities.Task>();
    public ICollection<Progress> Progress { get; set; } = new List<Progress>();
}
