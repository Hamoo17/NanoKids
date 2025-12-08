namespace NanoKids.Core.Entities;

/// <summary>
/// Subscription plan for tenants with feature limits and pricing
/// </summary>
public class Plan
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    
    // Feature Limits
    public int StudentLimit { get; set; }
    public int BranchLimit { get; set; }
    public int TeacherLimit { get; set; }
    public int ClassLimit { get; set; }
    
    // Pricing
    public decimal RegularPrice { get; set; }
    public decimal? SalePrice { get; set; }
    public string Currency { get; set; } = "EGP";
    
    // Features
    public bool IsFeatured { get; set; }
    public bool HasFreeTrial { get; set; }
    public int FreeTrialPeriodDays { get; set; }
    
    // Status
    public bool IsActive { get; set; }
    
    // Display
    public int DisplayOrder { get; set; }
    public string? BadgeText { get; set; } // e.g., "Most Popular", "Best Value"
    
    // Features list (JSON)
    public string? Features { get; set; } // JSON array of features
    
    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
