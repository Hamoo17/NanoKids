using FluentValidation;
using NanoKids.Application.Subscriptions.DTOs;

namespace NanoKids.Application.Subscriptions.Validators;

public class CreateSubscriptionRequestValidator : AbstractValidator<CreateSubscriptionDto>
{
    public CreateSubscriptionRequestValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty().WithMessage("Tenant ID is required")
            .Length(3, 100).WithMessage("Tenant ID must be between 3 and 100 characters");

        RuleFor(x => x.PlanId)
            .NotEmpty().WithMessage("Plan ID is required");
    }
}

public class UpdateSubscriptionRequestValidator : AbstractValidator<UpdateSubscriptionDto>
{
    public UpdateSubscriptionRequestValidator()
    {
        // AutoRenew is a boolean, no validation needed - always valid
    }
}
