namespace Eduguide.Domain.Entities;

public class Book
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    // academic_level: enum values not defined in the ERD -> stored as string for now.
    public string? AcademicLevel { get; set; }
    public decimal? Price { get; set; }
    public string? Description { get; set; }
    public string? Title { get; set; }

    public ICollection<BookEnrollment> Enrollments { get; set; } = new List<BookEnrollment>();
}
