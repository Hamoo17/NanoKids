using NanoKids.Application.Subscriptions.DTOs;
using NanoKids.Core.Entities;

namespace NanoKids.Application.Subscriptions.Queries;

public interface ISubscriptionRepository
{
    Task<List<Subscription>> GetAllAsync(string? tenantId = null, SubscriptionStatus? status = null);
    Task<Subscription?> GetByIdAsync(Guid id);
    Task<Subscription?> GetByTenantIdAsync(string tenantId);
    Task<List<Subscription>> GetAllWithPlansAsync();
}

public class GetSubscriptionsQueryHandler
{
    private readonly ISubscriptionRepository _repository;

    public GetSubscriptionsQueryHandler(ISubscriptionRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SubscriptionDto>> Handle(string? tenantId = null, SubscriptionStatus? status = null)
    {
        var subscriptions = await _repository.GetAllAsync(tenantId, status);
        return subscriptions.Select(MapToDto).ToList();
    }

    public async Task<SubscriptionDto?> GetById(Guid id)
    {
        var subscription = await _repository.GetByIdAsync(id);
        return subscription == null ? null : MapToDto(subscription);
    }

    public async Task<SubscriptionDto?> GetByTenantId(string tenantId)
    {
        var subscription = await _repository.GetByTenantIdAsync(tenantId);
        return subscription == null ? null : MapToDto(subscription);
    }

    public async Task<SubscriptionStatsDto> GetStats()
    {
        var subscriptions = await _repository.GetAllWithPlansAsync();

        return new SubscriptionStatsDto
        {
            TotalSubscriptions = subscriptions.Count,
            ActiveSubscriptions = subscriptions.Count(s => s.Status == SubscriptionStatus.Active),
            TrialSubscriptions = subscriptions.Count(s => s.Status == SubscriptionStatus.Trial),
            ExpiredSubscriptions = subscriptions.Count(s => s.Status == SubscriptionStatus.Expired),
            CancelledSubscriptions = subscriptions.Count(s => s.Status == SubscriptionStatus.Cancelled),
            MonthlyRevenue = subscriptions
                .Where(s => s.Status == SubscriptionStatus.Active)
                .Sum(s => s.Plan?.SalePrice ?? s.Plan?.RegularPrice ?? 0)
        };
    }

    private static SubscriptionDto MapToDto(Subscription subscription) => new()
    {
        Id = subscription.Id,
        TenantId = subscription.TenantId,
        PlanId = subscription.PlanId,
        PlanName = subscription.Plan?.Name ?? "Unknown",
        Status = subscription.Status,
        StartDate = subscription.StartDate,
        EndDate = subscription.EndDate,
        RenewalDate = subscription.RenewalDate,
        CancelledAt = subscription.CancelledAt,
        AutoRenew = subscription.AutoRenew,
        IsTrialUsed = subscription.IsTrialPeriod,
        CreatedAt = subscription.CreatedAt,
        UpdatedAt = subscription.UpdatedAt
    };
}
