namespace Eduguide.Domain.Entities;

public class Document
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;

    /// <summary>URL of the stored document.</summary>
    public string DocumentUrl { get; set; } = null!;
    public string? AcademicLevel { get; set; }

    public User User { get; set; } = null!;
}
