namespace Eduguide.Domain.Entities;

public class SubscriptionPlan
{
    public int Id { get; set; }
    public int DurationDays { get; set; }

    // name: enum values not defined in the ERD -> stored as string for now.
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? Description { get; set; }
    public string? Title { get; set; }

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<CoursePlanAccess> CourseAccesses { get; set; } = new List<CoursePlanAccess>();
}
