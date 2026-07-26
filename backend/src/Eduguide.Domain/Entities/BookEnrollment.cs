using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

/// <summary>UNIQUE(user_id, book_id) WHERE status &lt;&gt; 'refused' — configured in DbContext.</summary>
public class BookEnrollment
{
    public int Id { get; set; }
    public int? PaymentId { get; set; }
    public int UserId { get; set; }
    public int BookId { get; set; }
    public BookEnrollmentStatus Status { get; set; } = BookEnrollmentStatus.Pending;

    public User User { get; set; } = null!;
    public Book Book { get; set; } = null!;
    public Payment? Payment { get; set; }
}
