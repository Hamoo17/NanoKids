using FluentValidation;
using NanoKids.Application.Plans.DTOs;

namespace NanoKids.Application.Plans.Validators;

public class CreatePlanDtoValidator : AbstractValidator<CreatePlanDto>
{
    public CreatePlanDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(512);
        RuleFor(x => x.StudentLimit).GreaterThan(0);
        RuleFor(x => x.BranchLimit).GreaterThan(0);
        RuleFor(x => x.TeacherLimit).GreaterThan(0);
        RuleFor(x => x.ClassLimit).GreaterThan(0);
        RuleFor(x => x.RegularPrice).GreaterThan(0);
        RuleFor(x => x.SalePrice).GreaterThan(0).When(x => x.SalePrice.HasValue);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
        RuleFor(x => x.FreeTrialPeriodDays).GreaterThanOrEqualTo(0);
    }
}

public class UpdatePlanDtoValidator : AbstractValidator<UpdatePlanDto>
{
    public UpdatePlanDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(512);
        RuleFor(x => x.StudentLimit).GreaterThan(0);
        RuleFor(x => x.BranchLimit).GreaterThan(0);
        RuleFor(x => x.TeacherLimit).GreaterThan(0);
        RuleFor(x => x.ClassLimit).GreaterThan(0);
        RuleFor(x => x.RegularPrice).GreaterThan(0);
        RuleFor(x => x.SalePrice).GreaterThan(0).When(x => x.SalePrice.HasValue);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
        RuleFor(x => x.FreeTrialPeriodDays).GreaterThanOrEqualTo(0);
    }
}
