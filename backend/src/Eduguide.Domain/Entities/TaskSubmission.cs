using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

public class TaskSubmission
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TaskId { get; set; }
    public string? FileUrl { get; set; }
    public DateTime SubmitAt { get; set; }
    public TaskStatusEnum Status { get; set; } = TaskStatusEnum.Pending;

    public User User { get; set; } = null!;
    public Eduguide.Domain.Entities.Task Task { get; set; } = null!;
    public TaskCorrection? Correction { get; set; }
}
