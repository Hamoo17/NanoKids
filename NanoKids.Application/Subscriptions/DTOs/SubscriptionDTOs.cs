using NanoKids.Core.Entities;

namespace NanoKids.Application.Subscriptions.DTOs;

public record SubscriptionDto
{
    public Guid Id { get; init; }
    public string TenantId { get; init; } = null!;
    public Guid PlanId { get; init; }
    public string PlanName { get; init; } = null!;
    public SubscriptionStatus Status { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public DateTime? RenewalDate { get; init; }
    public DateTime? CancelledAt { get; init; }
    public bool AutoRenew { get; init; }
    public bool IsTrialUsed { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreateSubscriptionDto
{
    public string TenantId { get; init; } = null!;
    public Guid PlanId { get; init; }
    public bool AutoRenew { get; init; } = true;
    public bool StartTrial { get; init; } = false;
}

public record UpdateSubscriptionDto
{
    public bool AutoRenew { get; init; }
}

public record SubscriptionStatsDto
{
    public int TotalSubscriptions { get; init; }
    public int ActiveSubscriptions { get; init; }
    public int TrialSubscriptions { get; init; }
    public int ExpiredSubscriptions { get; init; }
    public int CancelledSubscriptions { get; init; }
    public decimal MonthlyRevenue { get; init; }
}
