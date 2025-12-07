namespace NanoKids.Core.Entities;

/// <summary>
/// Tenant-specific settings stored in the tenant's database.
/// Contains subscription plan info and limits.
/// </summary>
public class TenantSettings : BaseEntity
{
    /// <summary>
    /// Reference to the plan in the central database.
    /// </summary>
    public string PlanId { get; set; } = null!;

    /// <summary>
    /// Maximum number of active students allowed by the current plan.
    /// </summary>
    public int StudentLimit { get; set; }

    /// <summary>
    /// Maximum number of branches allowed (0 = unlimited).
    /// </summary>
    public int BranchLimit { get; set; }

    /// <summary>
    /// Subscription renewal date.
    /// </summary>
    public DateTime RenewalDate { get; set; }

    /// <summary>
    /// Current billing status.
    /// </summary>
    public BillingStatus BillingStatus { get; set; } = BillingStatus.Active;

    /// <summary>
    /// Monthly subscription cost at time of last renewal.
    /// </summary>
    public decimal MonthlyPrice { get; set; }
}

public enum BillingStatus
{
    Active,
    Overdue,
    Cancelled,
    Trial
}
