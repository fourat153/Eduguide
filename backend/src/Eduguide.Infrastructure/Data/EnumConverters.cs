using DomainEnums = Eduguide.Domain.Enums;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Eduguide.Infrastructure.Data;

/// <summary>
/// Value converters that store each enum as the exact snake_case string the original
/// SQLAlchemy/FastAPI app used, so the PostgreSQL data stays byte-for-byte compatible.
/// The C# members are PascalCase, so a plain ToLower() would not produce values like
/// "not_verified" or "in_progress" — the mappings below are therefore explicit.
///
/// Converters take Expression trees, which cannot contain switch/throw expressions, so
/// every mapping is written as nested ternaries. An unmapped value falls through to the
/// last branch; since every enum member is covered explicitly, that branch is never hit
/// for valid data.
/// </summary>
public static class EnumConverters
{
    public static readonly ValueConverter<DomainEnums.Role, string> Role = new(
        v => v == DomainEnums.Role.Admin ? "admin"
            : v == DomainEnums.Role.Teacher ? "teacher"
            : "student",
        v => v == "admin" ? DomainEnums.Role.Admin
            : v == "teacher" ? DomainEnums.Role.Teacher
            : DomainEnums.Role.Student);

    public static readonly ValueConverter<DomainEnums.ActiveStatus, string> ActiveStatus = new(
        v => v == DomainEnums.ActiveStatus.Active ? "active" : "inactive",
        v => v == "active" ? DomainEnums.ActiveStatus.Active : DomainEnums.ActiveStatus.Inactive);

    public static readonly ValueConverter<DomainEnums.VerificationStatus, string> VerificationStatus = new(
        v => v == DomainEnums.VerificationStatus.Verified ? "verified" : "not_verified",
        v => v == "verified" ? DomainEnums.VerificationStatus.Verified : DomainEnums.VerificationStatus.NotVerified);

    public static readonly ValueConverter<DomainEnums.NotificationStatus, string> NotificationStatus = new(
        v => v == DomainEnums.NotificationStatus.Seen ? "seen" : "not_seen",
        v => v == "seen" ? DomainEnums.NotificationStatus.Seen : DomainEnums.NotificationStatus.NotSeen);

    public static readonly ValueConverter<DomainEnums.ProgressStatus, string> ProgressStatus = new(
        v => v == DomainEnums.ProgressStatus.InProgress ? "in_progress"
            : v == DomainEnums.ProgressStatus.Done ? "done"
            : "not_started",
        v => v == "in_progress" ? DomainEnums.ProgressStatus.InProgress
            : v == "done" ? DomainEnums.ProgressStatus.Done
            : DomainEnums.ProgressStatus.NotStarted);

    public static readonly ValueConverter<DomainEnums.SubscriptionStatus, string> SubscriptionStatus = new(
        v => v == DomainEnums.SubscriptionStatus.Active ? "active"
            : v == DomainEnums.SubscriptionStatus.Pending ? "pending"
            : "expired",
        v => v == "active" ? DomainEnums.SubscriptionStatus.Active
            : v == "pending" ? DomainEnums.SubscriptionStatus.Pending
            : DomainEnums.SubscriptionStatus.Expired);

    public static readonly ValueConverter<DomainEnums.TaskStatusEnum, string> TaskStatus = new(
        v => v == DomainEnums.TaskStatusEnum.Pending ? "pending" : "corrected",
        v => v == "pending" ? DomainEnums.TaskStatusEnum.Pending : DomainEnums.TaskStatusEnum.Corrected);

    public static readonly ValueConverter<DomainEnums.BookEnrollmentStatus, string> BookEnrollmentStatus = new(
        v => v == DomainEnums.BookEnrollmentStatus.Pending ? "pending"
            : v == DomainEnums.BookEnrollmentStatus.Accepted ? "accepted"
            : "refused",
        v => v == "pending" ? DomainEnums.BookEnrollmentStatus.Pending
            : v == "accepted" ? DomainEnums.BookEnrollmentStatus.Accepted
            : DomainEnums.BookEnrollmentStatus.Refused);

    public static readonly ValueConverter<DomainEnums.PaymentStatus, string> PaymentStatus = new(
        v => v == DomainEnums.PaymentStatus.Pending ? "pending"
            : v == DomainEnums.PaymentStatus.Accepted ? "accepted"
            : "refused",
        v => v == "pending" ? DomainEnums.PaymentStatus.Pending
            : v == "accepted" ? DomainEnums.PaymentStatus.Accepted
            : DomainEnums.PaymentStatus.Refused);

    public static readonly ValueConverter<DomainEnums.PreviewStatus, string> PreviewStatus = new(
        v => v == DomainEnums.PreviewStatus.IsPreview ? "is_preview" : "is_not_preview",
        v => v == "is_preview" ? DomainEnums.PreviewStatus.IsPreview : DomainEnums.PreviewStatus.IsNotPreview);

    public static readonly ValueConverter<DomainEnums.CodeStatus, string> CodeStatus = new(
        v => v == DomainEnums.CodeStatus.Pending ? "pending"
            : v == DomainEnums.CodeStatus.Used ? "used"
            : "expired",
        v => v == "pending" ? DomainEnums.CodeStatus.Pending
            : v == "used" ? DomainEnums.CodeStatus.Used
            : DomainEnums.CodeStatus.Expired);
}
