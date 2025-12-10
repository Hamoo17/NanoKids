namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a payment plan available within a branch.
/// </summary>
public class PaymentPlan : BranchScopedEntity
{
    public string PlanName { get; set; } = null!;
    public int DurationDays { get; set; }
    public string? Description { get; set; }

    // Navigation property
    public ICollection<StudentSubscription> StudentSubscriptions { get; set; } = [];
}
