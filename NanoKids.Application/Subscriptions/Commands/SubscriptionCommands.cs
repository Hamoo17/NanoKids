using NanoKids.Application.Subscriptions.DTOs;
using NanoKids.Application.Subscriptions.Queries;
using NanoKids.Core.Entities;

namespace NanoKids.Application.Subscriptions.Commands;

public interface ISubscriptionWriteRepository
{
    Task<Subscription> AddAsync(Subscription subscription);
    Task<Subscription> UpdateAsync(Subscription subscription);
    Task<Plan?> GetPlanAsync(Guid planId);
}

public record CreateSubscriptionCommand(CreateSubscriptionDto Dto);

public class CreateSubscriptionCommandHandler
{
    private readonly ISubscriptionWriteRepository _repository;

    public CreateSubscriptionCommandHandler(ISubscriptionWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<SubscriptionDto> Handle(CreateSubscriptionCommand command)
    {
        var plan = await _repository.GetPlanAsync(command.Dto.PlanId);
        if (plan == null)
            throw new InvalidOperationException($"Plan with ID {command.Dto.PlanId} not found");

        var startDate = DateTime.UtcNow;
        var isTrialPeriod = false;
        var status = SubscriptionStatus.Active;
        var endDate = startDate.AddDays(30); // Default 30 days
        DateTime? trialEndDate = null;

        // Handle trial period
        if (command.Dto.StartTrial && plan.HasFreeTrial)
        {
            status = SubscriptionStatus.Trial;
            isTrialPeriod = true;
            trialEndDate = startDate.AddDays(plan.FreeTrialPeriodDays);
            endDate = trialEndDate.Value;
        }

        var subscription = new Subscription
        {
            Id = Guid.NewGuid(),
            TenantId = command.Dto.TenantId,
            PlanId = command.Dto.PlanId,
            Status = status,
            StartDate = startDate,
            EndDate = endDate,
            RenewalDate = endDate,
            AutoRenew = command.Dto.AutoRenew,
            IsTrialPeriod = isTrialPeriod,
            TrialEndDate = trialEndDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(subscription);
        created.Plan = plan;

        return MapToDto(created);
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

public record UpdateSubscriptionCommand(Guid Id, UpdateSubscriptionDto Dto);

public class UpdateSubscriptionCommandHandler
{
    private readonly ISubscriptionRepository _readRepo;
    private readonly ISubscriptionWriteRepository _writeRepo;

    public UpdateSubscriptionCommandHandler(ISubscriptionRepository readRepo, ISubscriptionWriteRepository writeRepo)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
    }

    public async Task<SubscriptionDto> Handle(UpdateSubscriptionCommand command)
    {
        var subscription = await _readRepo.GetByIdAsync(command.Id);
        
        if (subscription == null)
            throw new InvalidOperationException($"Subscription with ID {command.Id} not found");

        subscription.AutoRenew = command.Dto.AutoRenew;
        subscription.UpdatedAt = DateTime.UtcNow;

        var updated = await _writeRepo.UpdateAsync(subscription);

        return MapToDto(updated);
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

public record CancelSubscriptionCommand(Guid Id);

public class CancelSubscriptionCommandHandler
{
    private readonly ISubscriptionRepository _readRepo;
    private readonly ISubscriptionWriteRepository _writeRepo;

    public CancelSubscriptionCommandHandler(ISubscriptionRepository readRepo, ISubscriptionWriteRepository writeRepo)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
    }

    public async Task Handle(CancelSubscriptionCommand command)
    {
        var subscription = await _readRepo.GetByIdAsync(command.Id);
        if (subscription == null)
            throw new InvalidOperationException($"Subscription with ID {command.Id} not found");

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.CancelledAt = DateTime.UtcNow;
        subscription.AutoRenew = false;
        subscription.UpdatedAt = DateTime.UtcNow;

        await _writeRepo.UpdateAsync(subscription);
    }
}
