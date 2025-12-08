using Microsoft.EntityFrameworkCore;
using NanoKids.Application.Plans.DTOs;
using NanoKids.Core.Entities;

namespace NanoKids.Application.Plans.Queries;

public interface IPlanRepository
{
    Task<List<Plan>> GetPlansAsync(bool? isActive = null, bool? isFeatured = null);
    Task<Plan?> GetByIdAsync(Guid id);
}

public class GetPlansQueryHandler
{
    private readonly IPlanRepository _repository;

    public GetPlansQueryHandler(IPlanRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PlanDto>> Handle(bool? isActive = null, bool? isFeatured = null)
    {
        var plans = await _repository.GetPlansAsync(isActive, isFeatured);
        return plans.Select(MapToDto).ToList();
    }

    public async Task<PlanDto?> GetById(Guid id)
    {
        var plan = await _repository.GetByIdAsync(id);
        return plan == null ? null : MapToDto(plan);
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
