namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a student subscription to a payment plan within a branch.
/// </summary>
public class StudentSubscription : BranchScopedEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public Guid? Sub_TypeID { get; set; }
    public PaymentPlan? PaymentPlan { get; set; }

    public Guid PaymentPlanId { get; set; }

    public DateTime Start_Date { get; set; }
    public DateTime? End_Date { get; set; }
    public StudentSubscriptionStatus Status { get; set; } = StudentSubscriptionStatus.Active;
    public DateTime? Due_Date { get; set; }
    public decimal Price { get; set; }

    // Navigation property
    public ICollection<StudentPayment> Payments { get; set; } = [];
}

public enum StudentSubscriptionStatus
{
    Active,
    Expired,
    Suspended,
    Cancelled
}
