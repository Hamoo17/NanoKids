using FluentValidation;
using NanoKids.Application.Roles.DTOs;

namespace NanoKids.Application.Roles.Validators;

/// <summary>
/// Validator for CreateRoleDto.
/// </summary>
public class CreateRoleDtoValidator : AbstractValidator<CreateRoleDto>
{
    public CreateRoleDtoValidator()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty().WithMessage("Role name is required")
            .MaximumLength(128).WithMessage("Role name cannot exceed 128 characters");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");
    }
}

/// <summary>
/// Validator for UpdateRoleDto.
/// </summary>
public class UpdateRoleDtoValidator : AbstractValidator<UpdateRoleDto>
{
    public UpdateRoleDtoValidator()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty().WithMessage("Role name is required")
            .MaximumLength(128).WithMessage("Role name cannot exceed 128 characters");
    }
}
