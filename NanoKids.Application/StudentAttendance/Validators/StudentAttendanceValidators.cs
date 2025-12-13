using FluentValidation;
using NanoKids.Application.StudentAttendance.DTOs;

namespace NanoKids.Application.StudentAttendance.Validators;

public class CreateStudentAttendanceDtoValidator : AbstractValidator<CreateStudentAttendanceDto>
{
    public CreateStudentAttendanceDtoValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student is required");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Date cannot be in the future");

        RuleFor(x => x.AttendanceStatus)
            .IsInEnum().WithMessage("Invalid attendance status");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch is required");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");

        RuleFor(x => x.CheckInTime)
            .LessThan(x => x.CheckOutTime)
            .When(x => x.CheckInTime.HasValue && x.CheckOutTime.HasValue)
            .WithMessage("Check-in time must be before check-out time");
    }
}

public class UpdateStudentAttendanceDtoValidator : AbstractValidator<UpdateStudentAttendanceDto>
{
    public UpdateStudentAttendanceDtoValidator()
    {
        RuleFor(x => x.AttendanceStatus)
            .IsInEnum().WithMessage("Invalid attendance status");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");

        RuleFor(x => x.CheckInTime)
            .LessThan(x => x.CheckOutTime)
            .When(x => x.CheckInTime.HasValue && x.CheckOutTime.HasValue)
            .WithMessage("Check-in time must be before check-out time");
    }
}

public class BulkAttendanceDtoValidator : AbstractValidator<BulkAttendanceDto>
{
    public BulkAttendanceDtoValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Date cannot be in the future");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch is required");

        RuleFor(x => x.Entries)
            .NotEmpty().WithMessage("At least one student entry is required");

        RuleForEach(x => x.Entries).ChildRules(entry =>
        {
            entry.RuleFor(e => e.StudentId)
                .NotEmpty().WithMessage("Student ID is required");

            entry.RuleFor(e => e.AttendanceStatus)
                .IsInEnum().WithMessage("Invalid attendance status");

            entry.RuleFor(e => e.Reason)
                .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");
        });
    }
}
