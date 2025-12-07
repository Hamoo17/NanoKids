using FluentValidation;
using NanoKids.Application.Tenants.DTOs;

namespace NanoKids.Application.Tenants.Validators;

/// <summary>
/// Validator for CreateTenantRequest.
/// </summary>
public class CreateTenantRequestValidator : AbstractValidator<CreateTenantRequest>
{
    public CreateTenantRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tenant name is required")
            .MaximumLength(200).WithMessage("Tenant name cannot exceed 200 characters");

        RuleFor(x => x.Identifier)
            .NotEmpty().WithMessage("Identifier (subdomain) is required")
            .MaximumLength(50).WithMessage("Identifier cannot exceed 50 characters")
            .Matches("^[a-z0-9-]+$").WithMessage("Identifier can only contain lowercase letters, numbers, and hyphens")
            .Must(id => !id.StartsWith('-') && !id.EndsWith('-'))
                .WithMessage("Identifier cannot start or end with a hyphen");

        RuleFor(x => x.AdminEmail)
            .NotEmpty().WithMessage("Admin email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(256).WithMessage("Email cannot exceed 256 characters");

        RuleFor(x => x.PlanId)
            .NotEmpty().WithMessage("Plan ID is required");

        RuleFor(x => x.StudentLimit)
            .GreaterThan(0).WithMessage("Student limit must be greater than 0");
    }
}

/// <summary>
/// Validator for UpdateTenantRequest.
/// </summary>
public class UpdateTenantRequestValidator : AbstractValidator<UpdateTenantRequest>
{
    public UpdateTenantRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Name))
            .WithMessage("Tenant name cannot exceed 200 characters");

        RuleFor(x => x.AdminEmail)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.AdminEmail))
            .WithMessage("Invalid email format");
    }
}
