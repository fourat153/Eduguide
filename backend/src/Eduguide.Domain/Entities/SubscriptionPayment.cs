using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

public class SubscriptionPayment
{
    public int Id { get; set; }
    public int SubscriptionId { get; set; }
    public DateOnly? PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string? AttachedFileLink { get; set; }
    public string? RejectionReason { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
    public int? ReviewedById { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public Subscription Subscription { get; set; } = null!;
    public User? Reviewer { get; set; }
}
