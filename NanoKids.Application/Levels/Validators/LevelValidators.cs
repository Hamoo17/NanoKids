using FluentValidation;
using NanoKids.Application.Levels.DTOs;

namespace NanoKids.Application.Levels.Validators;

/// <summary>
/// Validator for CreateLevelDto.
/// </summary>
public class CreateLevelDtoValidator : AbstractValidator<CreateLevelDto>
{
    public CreateLevelDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(128).WithMessage("Name cannot exceed 128 characters");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");
    }
}

/// <summary>
/// Validator for UpdateLevelDto.
/// </summary>
public class UpdateLevelDtoValidator : AbstractValidator<UpdateLevelDto>
{
    public UpdateLevelDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(128).WithMessage("Name cannot exceed 128 characters");
    }
}
