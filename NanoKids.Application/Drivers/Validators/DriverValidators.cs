using FluentValidation;
using NanoKids.Application.Drivers.DTOs;

namespace NanoKids.Application.Drivers.Validators;

/// <summary>
/// Validator for CreateDriverDto.
/// </summary>
public class CreateDriverDtoValidator : AbstractValidator<CreateDriverDto>
{
    public CreateDriverDtoValidator()
    {
        RuleFor(x => x.DriverName)
            .NotEmpty().WithMessage("Driver name is required")
            .MaximumLength(256).WithMessage("Driver name cannot exceed 256 characters");

        RuleFor(x => x.Phone)
            .MaximumLength(50).WithMessage("Phone cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.Address)
            .MaximumLength(512).WithMessage("Address cannot exceed 512 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        RuleFor(x => x.IDNumber)
            .MaximumLength(50).WithMessage("ID number cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.IDNumber));

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");
    }
}

/// <summary>
/// Validator for UpdateDriverDto.
/// </summary>
public class UpdateDriverDtoValidator : AbstractValidator<UpdateDriverDto>
{
    public UpdateDriverDtoValidator()
    {
        RuleFor(x => x.DriverName)
            .NotEmpty().WithMessage("Driver name is required")
            .MaximumLength(256).WithMessage("Driver name cannot exceed 256 characters");

        RuleFor(x => x.Phone)
            .MaximumLength(50).WithMessage("Phone cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.Address)
            .MaximumLength(512).WithMessage("Address cannot exceed 512 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        RuleFor(x => x.IDNumber)
            .MaximumLength(50).WithMessage("ID number cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.IDNumber));
    }
}
