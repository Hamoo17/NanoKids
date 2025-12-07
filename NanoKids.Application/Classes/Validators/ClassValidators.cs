using FluentValidation;
using NanoKids.Application.Classes.DTOs;

namespace NanoKids.Application.Classes.Validators;

public class CreateClassDtoValidator : AbstractValidator<CreateClassDto>
{
    public CreateClassDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Class name is required")
            .MaximumLength(128).WithMessage("Class name cannot exceed 128 characters");

        RuleFor(x => x.Description)
            .MaximumLength(512).WithMessage("Description cannot exceed 512 characters");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Capacity cannot exceed 100");

        RuleFor(x => x.AgeGroup)
            .IsInEnum().WithMessage("Invalid age group");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");
    }
}

public class UpdateClassDtoValidator : AbstractValidator<UpdateClassDto>
{
    public UpdateClassDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Class name is required")
            .MaximumLength(128).WithMessage("Class name cannot exceed 128 characters");

        RuleFor(x => x.Description)
            .MaximumLength(512).WithMessage("Description cannot exceed 512 characters");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Capacity cannot exceed 100");

        RuleFor(x => x.AgeGroup)
            .IsInEnum().WithMessage("Invalid age group");
    }
}
