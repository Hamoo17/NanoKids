using FluentValidation;
using NanoKids.Application.Buses.DTOs;

namespace NanoKids.Application.Buses.Validators;

/// <summary>
/// Validator for CreateBusDto.
/// </summary>
public class CreateBusDtoValidator : AbstractValidator<CreateBusDto>
{
    public CreateBusDtoValidator()
    {
        RuleFor(x => x.BusName)
            .NotEmpty().WithMessage("Bus name is required")
            .MaximumLength(128).WithMessage("Bus name cannot exceed 128 characters");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");
    }
}

/// <summary>
/// Validator for UpdateBusDto.
/// </summary>
public class UpdateBusDtoValidator : AbstractValidator<UpdateBusDto>
{
    public UpdateBusDtoValidator()
    {
        RuleFor(x => x.BusName)
            .NotEmpty().WithMessage("Bus name is required")
            .MaximumLength(128).WithMessage("Bus name cannot exceed 128 characters");
    }
}
