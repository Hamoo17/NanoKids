using FluentValidation;
using NanoKids.Application.Staff.DTOs;

namespace NanoKids.Application.Staff.Validators;

/// <summary>
/// Validator for CreateStaffDto.
/// </summary>
public class CreateStaffDtoValidator : AbstractValidator<CreateStaffDto>
{
    public CreateStaffDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.HireDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Hire date cannot be in the future")
            .When(x => x.HireDate.HasValue);

        RuleFor(x => x.BaseSalary)
            .GreaterThanOrEqualTo(0).WithMessage("Base salary must be 0 or greater");

        RuleFor(x => x.DeviceUserID)
            .MaximumLength(50).WithMessage("Device user ID cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.DeviceUserID));

        RuleFor(x => x.WorkEndTime)
            .GreaterThan(x => x.WorkStartTime).WithMessage("Work end time must be after work start time")
            .When(x => x.WorkStartTime.HasValue && x.WorkEndTime.HasValue);

        RuleFor(x => x.GracePeriod)
            .GreaterThanOrEqualTo(0).WithMessage("Grace period must be 0 or greater");

        RuleFor(x => x.Work_days)
            .GreaterThanOrEqualTo(0).WithMessage("Work days must be 0 or greater")
            .LessThanOrEqualTo(30).WithMessage("Work days cannot exceed 30");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");
    }
}

/// <summary>
/// Validator for UpdateStaffDto.
/// </summary>
public class UpdateStaffDtoValidator : AbstractValidator<UpdateStaffDto>
{
    public UpdateStaffDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.HireDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Hire date cannot be in the future")
            .When(x => x.HireDate.HasValue);

        RuleFor(x => x.BaseSalary)
            .GreaterThanOrEqualTo(0).WithMessage("Base salary must be 0 or greater");

        RuleFor(x => x.DeviceUserID)
            .MaximumLength(50).WithMessage("Device user ID cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.DeviceUserID));

        RuleFor(x => x.WorkEndTime)
            .GreaterThan(x => x.WorkStartTime).WithMessage("Work end time must be after work start time")
            .When(x => x.WorkStartTime.HasValue && x.WorkEndTime.HasValue);

        RuleFor(x => x.GracePeriod)
            .GreaterThanOrEqualTo(0).WithMessage("Grace period must be 0 or greater");

        RuleFor(x => x.Work_days)
            .GreaterThanOrEqualTo(0).WithMessage("Work days must be 0 or greater")
            .LessThanOrEqualTo(30).WithMessage("Work days cannot exceed 30");
    }
}
