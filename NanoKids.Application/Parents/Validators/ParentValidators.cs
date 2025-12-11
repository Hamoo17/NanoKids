using FluentValidation;
using NanoKids.Application.Parents.DTOs;

namespace NanoKids.Application.Parents.Validators;

/// <summary>
/// Validator for CreateParentDto.
/// </summary>
public class CreateParentDtoValidator : AbstractValidator<CreateParentDto>
{
    public CreateParentDtoValidator()
    {
        // Father name validation
        RuleFor(x => x.FatherName)
            .NotEmpty().WithMessage("Father name is required")
            .MaximumLength(128).WithMessage("Father name cannot exceed 128 characters");

        // Father phone validation (optional)
        RuleFor(x => x.FatherPhone)
            .MaximumLength(20).WithMessage("Father phone cannot exceed 20 characters")
            .Matches(@"^\+?[0-9\s\-\(\)]+$").WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrWhiteSpace(x.FatherPhone));

        // Father email validation (optional)
        RuleFor(x => x.FatherEmail)
            .EmailAddress().WithMessage("Invalid email address")
            .MaximumLength(256).WithMessage("Email cannot exceed 256 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.FatherEmail));

        // Mother name validation (optional)
        RuleFor(x => x.MotherName)
            .MaximumLength(128).WithMessage("Mother name cannot exceed 128 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.MotherName));

        // Mother phone validation (optional)
        RuleFor(x => x.MotherPhone)
            .MaximumLength(20).WithMessage("Mother phone cannot exceed 20 characters")
            .Matches(@"^\+?[0-9\s\-\(\)]+$").WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrWhiteSpace(x.MotherPhone));

        // Address validation (optional)
        RuleFor(x => x.Address)
            .MaximumLength(512).WithMessage("Address cannot exceed 512 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        // BranchId validation
        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");
    }
}

/// <summary>
/// Validator for UpdateParentDto.
/// </summary>
public class UpdateParentDtoValidator : AbstractValidator<UpdateParentDto>
{
    public UpdateParentDtoValidator()
    {
        // Father name validation
        RuleFor(x => x.FatherName)
            .NotEmpty().WithMessage("Father name is required")
            .MaximumLength(128).WithMessage("Father name cannot exceed 128 characters");

        // Father phone validation (optional)
        RuleFor(x => x.FatherPhone)
            .MaximumLength(20).WithMessage("Father phone cannot exceed 20 characters")
            .Matches(@"^\+?[0-9\s\-\(\)]+$").WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrWhiteSpace(x.FatherPhone));

        // Father email validation (optional)
        RuleFor(x => x.FatherEmail)
            .EmailAddress().WithMessage("Invalid email address")
            .MaximumLength(256).WithMessage("Email cannot exceed 256 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.FatherEmail));

        // Mother name validation (optional)
        RuleFor(x => x.MotherName)
            .MaximumLength(128).WithMessage("Mother name cannot exceed 128 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.MotherName));

        // Mother phone validation (optional)
        RuleFor(x => x.MotherPhone)
            .MaximumLength(20).WithMessage("Mother phone cannot exceed 20 characters")
            .Matches(@"^\+?[0-9\s\-\(\)]+$").WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrWhiteSpace(x.MotherPhone));

        // Address validation (optional)
        RuleFor(x => x.Address)
            .MaximumLength(512).WithMessage("Address cannot exceed 512 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        // ParentStatus validation
        RuleFor(x => x.ParentStatus)
            .NotEmpty().WithMessage("Parent status is required")
            .Must(status => status == "Active" || status == "Inactive" || status == "Suspended")
            .WithMessage("Invalid parent status. Must be Active, Inactive, or Suspended");
    }
}
