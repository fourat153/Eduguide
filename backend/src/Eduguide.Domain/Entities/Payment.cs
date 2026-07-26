using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? AttachedFileLink { get; set; }
    public string? RejectionReason { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
    public int? ReviewedBy { get; set; }

    public User User { get; set; } = null!;
    public User? Reviewer { get; set; }
    public ICollection<BookEnrollment> BookEnrollments { get; set; } = new List<BookEnrollment>();
}
