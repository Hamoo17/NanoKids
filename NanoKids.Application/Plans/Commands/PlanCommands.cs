using NanoKids.Application.Plans.DTOs;
using NanoKids.Application.Plans.Queries;
using NanoKids.Core.Entities;

namespace NanoKids.Application.Plans.Commands;

public interface IPlanWriteRepository
{
    Task<Plan> AddAsync(Plan plan);
    Task<Plan> UpdateAsync(Plan plan);
    Task DeleteAsync(Guid id);
    Task<bool> HasActiveSubscriptionsAsync(Guid planId);
}

public record CreatePlanCommand(CreatePlanDto Dto);

public class CreatePlanCommandHandler
{
    private readonly IPlanWriteRepository _repository;

    public CreatePlanCommandHandler(IPlanWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task<PlanDto> Handle(CreatePlanCommand command)
    {
        var plan = new Plan
        {
            Id = Guid.NewGuid(),
            Name = command.Dto.Name,
            Description = command.Dto.Description,
            StudentLimit = command.Dto.StudentLimit,
            BranchLimit = command.Dto.BranchLimit,
            TeacherLimit = command.Dto.TeacherLimit,
            ClassLimit = command.Dto.ClassLimit,
            RegularPrice = command.Dto.RegularPrice,
            SalePrice = command.Dto.SalePrice,
            Currency = command.Dto.Currency,
            IsFeatured = command.Dto.IsFeatured,
            HasFreeTrial = command.Dto.HasFreeTrial,
            FreeTrialPeriodDays = command.Dto.FreeTrialPeriodDays,
            IsActive = command.Dto.IsActive,
            DisplayOrder = command.Dto.DisplayOrder,
            BadgeText = command.Dto.BadgeText,
            Features = command.Dto.Features,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(plan);
        return MapToDto(created);
    }

    private static PlanDto MapToDto(Plan plan) => new()
    {
        Id = plan.Id,
        Name = plan.Name,
        Description = plan.Description,
        StudentLimit = plan.StudentLimit,
        BranchLimit = plan.BranchLimit,
        TeacherLimit = plan.TeacherLimit,
        ClassLimit = plan.ClassLimit,
        RegularPrice = plan.RegularPrice,
        SalePrice = plan.SalePrice,
        Currency = plan.Currency,
        IsFeatured = plan.IsFeatured,
        HasFreeTrial = plan.HasFreeTrial,
        FreeTrialPeriodDays = plan.FreeTrialPeriodDays,
        IsActive = plan.IsActive,
        DisplayOrder = plan.DisplayOrder,
        BadgeText = plan.BadgeText,
        Features = plan.Features,
        CreatedAt = plan.CreatedAt,
        UpdatedAt = plan.UpdatedAt
    };
}

public record UpdatePlanCommand(Guid Id, UpdatePlanDto Dto);

public class UpdatePlanCommandHandler
{
    private readonly IPlanRepository _readRepo;
    private readonly IPlanWriteRepository _writeRepo;

    public UpdatePlanCommandHandler(IPlanRepository readRepo, IPlanWriteRepository writeRepo)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
    }

    public async Task<PlanDto> Handle(UpdatePlanCommand command)
    {
        var plan = await _readRepo.GetByIdAsync(command.Id);
        if (plan == null)
            throw new InvalidOperationException($"Plan with ID {command.Id} not found");

        plan.Name = command.Dto.Name;
        plan.Description = command.Dto.Description;
        plan.StudentLimit = command.Dto.StudentLimit;
        plan.BranchLimit = command.Dto.BranchLimit;
        plan.TeacherLimit = command.Dto.TeacherLimit;
        plan.ClassLimit = command.Dto.ClassLimit;
        plan.RegularPrice = command.Dto.RegularPrice;
        plan.SalePrice = command.Dto.SalePrice;
        plan.Currency = command.Dto.Currency;
        plan.IsFeatured = command.Dto.IsFeatured;
        plan.HasFreeTrial = command.Dto.HasFreeTrial;
        plan.FreeTrialPeriodDays = command.Dto.FreeTrialPeriodDays;
        plan.IsActive = command.Dto.IsActive;
        plan.DisplayOrder = command.Dto.DisplayOrder;
        plan.BadgeText = command.Dto.BadgeText;
        plan.Features = command.Dto.Features;
        plan.UpdatedAt = DateTime.UtcNow;

        var updated = await _writeRepo.UpdateAsync(plan);
        return MapToDto(updated);
    }

    private static PlanDto MapToDto(Plan plan) => new()
    {
        Id = plan.Id,
        Name = plan.Name,
        Description = plan.Description,
        StudentLimit = plan.StudentLimit,
        BranchLimit = plan.BranchLimit,
        TeacherLimit = plan.TeacherLimit,
        ClassLimit = plan.ClassLimit,
        RegularPrice = plan.RegularPrice,
        SalePrice = plan.SalePrice,
        Currency = plan.Currency,
        IsFeatured = plan.IsFeatured,
        HasFreeTrial = plan.HasFreeTrial,
        FreeTrialPeriodDays = plan.FreeTrialPeriodDays,
        IsActive = plan.IsActive,
        DisplayOrder = plan.DisplayOrder,
        BadgeText = plan.BadgeText,
        Features = plan.Features,
        CreatedAt = plan.CreatedAt,
        UpdatedAt = plan.UpdatedAt
    };
}

public record DeletePlanCommand(Guid Id);

public class DeletePlanCommandHandler
{
    private readonly IPlanWriteRepository _repository;

    public DeletePlanCommandHandler(IPlanWriteRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeletePlanCommand command)
    {
        var hasSubscriptions = await _repository.HasActiveSubscriptionsAsync(command.Id);
        if (hasSubscriptions)
            throw new InvalidOperationException("Cannot delete plan with active subscriptions");

        await _repository.DeleteAsync(command.Id);
    }
}
