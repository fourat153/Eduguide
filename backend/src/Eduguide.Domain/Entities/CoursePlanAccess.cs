namespace Eduguide.Domain.Entities;

/// <summary>UNIQUE(course_id, subscription_plan_id) — configured in DbContext.</summary>
public class CoursePlanAccess
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int SubscriptionPlanId { get; set; }

    public Course Course { get; set; } = null!;
    public SubscriptionPlan Plan { get; set; } = null!;
}
