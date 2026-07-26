using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public int? PostalCode { get; set; }
    public string? Phone { get; set; }
    public string Email { get; set; } = null!;
    public string HashedPassword { get; set; } = null!;
    public Role Role { get; set; } = Role.Student;
    public ActiveStatus IsActive { get; set; } = ActiveStatus.Active;
    public VerificationStatus IsVerified { get; set; } = VerificationStatus.NotVerified;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Relationships
    public ICollection<ConfirmationCode> ConfirmationCodes { get; set; } = new List<ConfirmationCode>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<Progress> Progress { get; set; } = new List<Progress>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();
    public ICollection<BookEnrollment> BookEnrollments { get; set; } = new List<BookEnrollment>();
    public ICollection<TaskSubmission> TaskSubmissions { get; set; } = new List<TaskSubmission>();

    public ICollection<TaskCorrection> TaskCorrections { get; set; } = new List<TaskCorrection>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Payment> ReviewedPayments { get; set; } = new List<Payment>();
    public ICollection<SubscriptionPayment> ReviewedSubscriptionPayments { get; set; } = new List<SubscriptionPayment>();
}
