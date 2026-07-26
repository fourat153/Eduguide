using Eduguide.Domain.Enums;

namespace Eduguide.Domain.Entities;

public class ConfirmationCode
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Email { get; set; } = null!;
    public string Code { get; set; } = null!;
    public CodeStatus Status { get; set; } = CodeStatus.Pending;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
