using FluentValidation;
using NanoKids.Application.Students.DTOs;

namespace NanoKids.Application.Students.Validators;

/// <summary>
/// Validator for CreateStudentDto.
/// </summary>
public class CreateStudentDtoValidator : AbstractValidator<CreateStudentDto>
{
    public CreateStudentDtoValidator()
    {
        // First name validation
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(128).WithMessage("First name cannot exceed 128 characters");

        // Last name validation
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(128).WithMessage("Last name cannot exceed 128 characters");

        // Date of birth validation
        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth cannot be in the future")
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-10)))
            .WithMessage("Student age cannot exceed 10 years");

        // Gender validation
        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage("Gender is required")
            .Must(gender => gender == "Male" || gender == "Female")
            .WithMessage("Gender must be Male or Female");

        // Period validation (optional)
        RuleFor(x => x.Period)
            .MaximumLength(50).WithMessage("Period cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Period));

        // Address validation (optional)
        RuleFor(x => x.Address)
            .MaximumLength(512).WithMessage("Address cannot exceed 512 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        // BranchId validation
        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");

        // Enrollment date validation (optional)
        RuleFor(x => x.EnrollmentDate)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Enrollment date cannot be in the future")
            .When(x => x.EnrollmentDate.HasValue);
    }
}

/// <summary>
/// Validator for UpdateStudentDto.
/// </summary>
public class UpdateStudentDtoValidator : AbstractValidator<UpdateStudentDto>
{
    public UpdateStudentDtoValidator()
    {
        // First name validation
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(128).WithMessage("First name cannot exceed 128 characters");

        // Last name validation
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(128).WithMessage("Last name cannot exceed 128 characters");

        // Date of birth validation
        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth cannot be in the future")
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-10)))
            .WithMessage("Student age cannot exceed 10 years");

        // Gender validation
        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage("Gender is required")
            .Must(gender => gender == "Male" || gender == "Female")
            .WithMessage("Gender must be Male or Female");

        // Period validation (optional)
        RuleFor(x => x.Period)
            .MaximumLength(50).WithMessage("Period cannot exceed 50 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Period));

        // Address validation (optional)
        RuleFor(x => x.Address)
            .MaximumLength(512).WithMessage("Address cannot exceed 512 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        // Enrollment date validation (optional)
        RuleFor(x => x.EnrollmentDate)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Enrollment date cannot be in the future")
            .When(x => x.EnrollmentDate.HasValue);

        // Withdrawal date validation (optional)
        RuleFor(x => x.WithdrawalDate)
            .GreaterThan(x => x.EnrollmentDate)
            .WithMessage("Withdrawal date must be after enrollment date")
            .When(x => x.WithdrawalDate.HasValue && x.EnrollmentDate.HasValue);
    }
}
