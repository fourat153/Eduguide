namespace Eduguide.Domain.Entities;

public class TaskCorrection
{
    public int Id { get; set; }
    public int TaskSubmissionId { get; set; }
    public int CorrectedBy { get; set; }
    public string? CorrectionUrl { get; set; }
    public string? Feedback { get; set; }
    public DateTimeOffset CorrectedAt { get; set; }

    public TaskSubmission Submission { get; set; } = null!;
    public User Corrector { get; set; } = null!;
}
