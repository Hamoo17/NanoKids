using FluentValidation;
using NanoKids.Application.Branches.DTOs;

namespace NanoKids.Application.Branches.Validators;

public class CreateBranchDtoValidator : AbstractValidator<CreateBranchDto>
{
    public CreateBranchDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Branch name is required")
            .MaximumLength(128).WithMessage("Branch name cannot exceed 128 characters");

        RuleFor(x => x.Address)
            .MaximumLength(256).WithMessage("Address cannot exceed 256 characters")
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address")
            .MaximumLength(128).WithMessage("Email cannot exceed 128 characters")
            .When(x => !string.IsNullOrEmpty(x.Email));
    }
}

public class UpdateBranchDtoValidator : AbstractValidator<UpdateBranchDto>
{
    public UpdateBranchDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Branch name is required")
            .MaximumLength(128).WithMessage("Branch name cannot exceed 128 characters");

        RuleFor(x => x.Address)
            .MaximumLength(256).WithMessage("Address cannot exceed 256 characters")
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("Phone cannot exceed 20 characters")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address")
            .MaximumLength(128).WithMessage("Email cannot exceed 128 characters")
            .When(x => !string.IsNullOrEmpty(x.Email));
    }
}
