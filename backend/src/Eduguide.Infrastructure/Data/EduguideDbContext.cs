using System.Text;
using Eduguide.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduguide.Infrastructure.Data;

public class EduguideDbContext(DbContextOptions<EduguideDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookEnrollment> BookEnrollments => Set<BookEnrollment>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<ConfirmationCode> ConfirmationCodes => Set<ConfirmationCode>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CoursePlanAccess> CoursePlanAccesses => Set<CoursePlanAccess>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Progress> Progress => Set<Progress>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<SubscriptionPayment> SubscriptionPayments => Set<SubscriptionPayment>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Eduguide.Domain.Entities.Task> Tasks => Set<Eduguide.Domain.Entities.Task>();
    public DbSet<TaskCorrection> TaskCorrections => Set<TaskCorrection>();
    public DbSet<TaskSubmission> TaskSubmissions => Set<TaskSubmission>();
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(255);
            entity.Property(u => u.FirstName).HasMaxLength(255);
            entity.Property(u => u.LastName).HasMaxLength(255);
            entity.Property(u => u.HashedPassword).HasMaxLength(255);
            entity.Property(u => u.Phone).HasMaxLength(50);
            entity.Property(u => u.Role).HasConversion(EnumConverters.Role);
            entity.Property(u => u.IsActive).HasConversion(EnumConverters.ActiveStatus);
            entity.Property(u => u.IsVerified).HasConversion(EnumConverters.VerificationStatus);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(u => u.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasMany(u => u.ReviewedPayments)
                .WithOne(p => p.Reviewer)
                .HasForeignKey(p => p.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(u => u.ReviewedSubscriptionPayments)
                .WithOne(sp => sp.Reviewer)
                .HasForeignKey(sp => sp.ReviewedById)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(u => u.TaskCorrections)
                .WithOne(tc => tc.Corrector)
                .HasForeignKey(tc => tc.CorrectedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(u => u.Payments)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("books");
            entity.Property(b => b.Name).HasMaxLength(255);
            entity.Property(b => b.AcademicLevel).HasMaxLength(100);
            entity.Property(b => b.Price).HasColumnType("numeric(10,2)");
            entity.Property(b => b.Description).HasMaxLength(1000);
            entity.Property(b => b.Title).HasMaxLength(255);
        });

        modelBuilder.Entity<BookEnrollment>(entity =>
        {
            entity.ToTable("book_enrollment");
            entity.Property(be => be.Status).HasConversion(EnumConverters.BookEnrollmentStatus);

            // UNIQUE(user_id, book_id) WHERE status <> 'refused'
            entity.HasIndex(be => new { be.UserId, be.BookId })
                .IsUnique()
                .HasDatabaseName("uq_book_enrollment_active")
                .HasFilter("status <> 'refused'");

            entity.HasOne(be => be.User)
                .WithMany(u => u.BookEnrollments)
                .HasForeignKey(be => be.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(be => be.Book)
                .WithMany(b => b.Enrollments)
                .HasForeignKey(be => be.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(be => be.Payment)
                .WithMany(p => p.BookEnrollments)
                .HasForeignKey(be => be.PaymentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.ToTable("comments");
            entity.Property(c => c.EntityType).HasMaxLength(100);

            entity.HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Parent)
                .WithMany(c => c.Replies)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConfirmationCode>(entity =>
        {
            entity.ToTable("confirmation_codes");
            entity.HasIndex(cc => cc.UserId);
            entity.HasIndex(cc => cc.Email);
            entity.HasIndex(cc => cc.Code).IsUnique();
            entity.Property(cc => cc.Email).HasMaxLength(255);
            entity.Property(cc => cc.Code).HasMaxLength(255);
            entity.Property(cc => cc.Status).HasConversion(EnumConverters.CodeStatus);
            entity.Property(cc => cc.CreatedAt).HasDefaultValueSql("now()");

            entity.HasOne(cc => cc.User)
                .WithMany(u => u.ConfirmationCodes)
                .HasForeignKey(cc => cc.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("courses");
            entity.Property(c => c.Title).HasMaxLength(255);
            entity.Property(c => c.Description).HasMaxLength(1000);
            entity.Property(c => c.AcademicLevel).HasMaxLength(100);
            entity.Property(c => c.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(c => c.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(c => c.Author)
                .WithMany(u => u.Courses)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CoursePlanAccess>(entity =>
        {
            entity.ToTable("course_plan_access");
            entity.HasIndex(cpa => new { cpa.CourseId, cpa.SubscriptionPlanId })
                .IsUnique()
                .HasDatabaseName("uq_course_plan_access");

            entity.HasOne(cpa => cpa.Course)
                .WithMany(c => c.PlanAccesses)
                .HasForeignKey(cpa => cpa.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(cpa => cpa.Plan)
                .WithMany(p => p.CourseAccesses)
                .HasForeignKey(cpa => cpa.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("document");
            entity.Property(d => d.Name).HasMaxLength(255);
            entity.Property(d => d.AcademicLevel).HasMaxLength(100);
            entity.Property(d => d.DocumentUrl).HasColumnName("document");

            entity.HasOne(d => d.User)
                .WithMany(u => u.Documents)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.ToTable("lesson");
            entity.Property(l => l.Title).HasMaxLength(255);
            entity.Property(l => l.IsPreview).HasConversion(EnumConverters.PreviewStatus);

            entity.HasOne(l => l.Course)
                .WithMany(c => c.Lessons)
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("notification");
            entity.Property(n => n.EntityType).HasMaxLength(100);
            entity.Property(n => n.CreatedOn).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("payment");
            entity.Property(p => p.Amount).HasColumnType("numeric(10,2)");
            entity.Property(p => p.Status).HasConversion(EnumConverters.PaymentStatus);
            entity.Property(p => p.SubmittedAt).HasDefaultValueSql("now()");

            entity.HasOne(p => p.Reviewer)
                .WithMany(u => u.ReviewedPayments)
                .HasForeignKey(p => p.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.ToTable("progress");
            entity.Property(p => p.Status).HasConversion(EnumConverters.ProgressStatus);
            entity.HasIndex(p => new { p.UserId, p.LessonId })
                .IsUnique()
                .HasDatabaseName("uq_progress_user_lesson");

            entity.HasOne(p => p.Lesson)
                .WithMany(l => l.Progress)
                .HasForeignKey(p => p.LessonId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.User)
                .WithMany(u => u.Progress)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.ToTable("subscription");
            entity.Property(s => s.Price).HasColumnType("numeric(10,2)");
            entity.Property(s => s.Status).HasConversion(EnumConverters.SubscriptionStatus);
            entity.Property(s => s.CreatedAt).HasDefaultValueSql("now()");

            // UNIQUE(user_id) WHERE status = 'active'
            entity.HasIndex(s => s.UserId)
                .IsUnique()
                .HasDatabaseName("uq_subscription_active_user")
                .HasFilter("status = 'active'");

            entity.HasOne(s => s.User)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Plan)
                .WithMany(p => p.Subscriptions)
                .HasForeignKey(s => s.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SubscriptionPayment>(entity =>
        {
            entity.ToTable("subscription_payment");
            entity.Property(sp => sp.Amount).HasColumnType("numeric(10,2)");
            entity.Property(sp => sp.Status).HasConversion(EnumConverters.PaymentStatus);
            entity.Property(sp => sp.SubmittedAt).HasDefaultValueSql("now()");

            entity.HasOne(sp => sp.Subscription)
                .WithMany(s => s.Payments)
                .HasForeignKey(sp => sp.SubscriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sp => sp.Reviewer)
                .WithMany(u => u.ReviewedSubscriptionPayments)
                .HasForeignKey(sp => sp.ReviewedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.ToTable("subscription_plan");
            entity.Property(sp => sp.Name).HasMaxLength(100);
            entity.Property(sp => sp.Price).HasColumnType("numeric(10,2)");
            entity.Property(sp => sp.Title).HasMaxLength(255);
            entity.Property(sp => sp.CreatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Eduguide.Domain.Entities.Task>(entity =>
        {
            entity.ToTable("task");
            entity.Property(t => t.Title).HasMaxLength(255);

            entity.HasOne(t => t.Lesson)
                .WithMany(l => l.Tasks)
                .HasForeignKey(t => t.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TaskCorrection>(entity =>
        {
            entity.ToTable("task_correction");
            entity.Property(tc => tc.CorrectedAt).HasDefaultValueSql("now()");

            entity.HasOne(tc => tc.Submission)
                .WithOne(ts => ts.Correction)
                .HasForeignKey<TaskCorrection>(tc => tc.TaskSubmissionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TaskSubmission>(entity =>
        {
            entity.ToTable("task_submission");
            entity.Property(ts => ts.Status).HasConversion(EnumConverters.TaskStatus);
            entity.Property(ts => ts.SubmitAt).HasDefaultValueSql("now()");

            entity.HasOne(ts => ts.User)
                .WithMany(u => u.TaskSubmissions)
                .HasForeignKey(ts => ts.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ts => ts.Task)
                .WithMany(t => t.Submissions)
                .HasForeignKey(ts => ts.TaskId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserNotification>(entity =>
        {
            entity.ToTable("user_notification");
            entity.Property(un => un.Status).HasConversion(EnumConverters.NotificationStatus);

            entity.HasOne(un => un.User)
                .WithMany(u => u.UserNotifications)
                .HasForeignKey(un => un.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(un => un.Notification)
                .WithMany(n => n.UserNotifications)
                .HasForeignKey(un => un.NotificationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Store every column as snake_case, matching the original SQLAlchemy schema
        // (first_name, is_active, created_at, status, ...). Runs last so it also
        // renames the columns set up by the explicit configuration above.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.GetColumnName()));
            }
        }
    }

    private static string ToSnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return name;
        }

        var builder = new StringBuilder(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c))
            {
                // Insert an underscore before an uppercase letter that follows a
                // lowercase/digit, or that starts a new word inside an acronym run.
                if (i > 0 &&
                    (!char.IsUpper(name[i - 1]) ||
                     (i + 1 < name.Length && !char.IsUpper(name[i + 1]))))
                {
                    builder.Append('_');
                }

                builder.Append(char.ToLowerInvariant(c));
            }
            else
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }
}
