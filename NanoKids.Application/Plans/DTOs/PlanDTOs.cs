using NanoKids.Core.Entities;

namespace NanoKids.Application.Plans.DTOs;

public record PlanDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Description { get; init; } = null!;
    public int StudentLimit { get; init; }
    public int BranchLimit { get; init; }
    public int TeacherLimit { get; init; }
    public int ClassLimit { get; init; }
    public decimal RegularPrice { get; init; }
    public decimal? SalePrice { get; init; }
    public string Currency { get; init; } = null!;
    public bool IsFeatured { get; init; }
    public bool HasFreeTrial { get; init; }
    public int FreeTrialPeriodDays { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
    public string? BadgeText { get; init; }
    public string? Features { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreatePlanDto
{
    public string Name { get; init; } = null!;
    public string Description { get; init; } = null!;
    public int StudentLimit { get; init; }
    public int BranchLimit { get; init; }
    public int TeacherLimit { get; init; }
    public int ClassLimit { get; init; }
    public decimal RegularPrice { get; init; }
    public decimal? SalePrice { get; init; }
    public string Currency { get; init; } = "USD";
    public bool IsFeatured { get; init; }
    public bool HasFreeTrial { get; init; }
    public int FreeTrialPeriodDays { get; init; }
    public bool IsActive { get; init; } = true;
    public int DisplayOrder { get; init; }
    public string? BadgeText { get; init; }
    public string? Features { get; init; }
}

public record UpdatePlanDto
{
    public string Name { get; init; } = null!;
    public string Description { get; init; } = null!;
    public int StudentLimit { get; init; }
    public int BranchLimit { get; init; }
    public int TeacherLimit { get; init; }
    public int ClassLimit { get; init; }
    public decimal RegularPrice { get; init; }
    public decimal? SalePrice { get; init; }
    public string Currency { get; init; } = "USD";
    public bool IsFeatured { get; init; }
    public bool HasFreeTrial { get; init; }
    public int FreeTrialPeriodDays { get; init; }
    public bool IsActive { get; init; }
    public int DisplayOrder { get; init; }
    public string? BadgeText { get; init; }
    public string? Features { get; init; }
}
