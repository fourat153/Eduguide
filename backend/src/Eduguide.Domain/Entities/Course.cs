namespace Eduguide.Domain.Entities;

public class Course
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

    // academic_level: enum values not defined in the ERD -> stored as string for now.
    public string? AcademicLevel { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public User Author { get; set; } = null!;
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<CoursePlanAccess> PlanAccesses { get; set; } = new List<CoursePlanAccess>();
}
