using FluentValidation;
using NanoKids.Application.StudentDailyTracking.DTOs;

namespace NanoKids.Application.StudentDailyTracking.Validators;

public class CreateStudentDailyTrackingDtoValidator : AbstractValidator<CreateStudentDailyTrackingDto>
{
    public CreateStudentDailyTrackingDtoValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student is required");

        RuleFor(x => x.TrackingDate)
            .NotEmpty().WithMessage("Tracking date is required");

        RuleFor(x => x.AttendanceStatus)
            .NotEmpty().WithMessage("Attendance status is required")
            .Must(BeValidAttendanceStatus).WithMessage("Invalid attendance status");

        RuleFor(x => x.WaterTakenCount)
            .GreaterThanOrEqualTo(0).WithMessage("Water count cannot be negative");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch is required");
    }

    private bool BeValidAttendanceStatus(string status)
    {
        return status is "Present" or "Absent" or "Late" or "Excused";
    }
}

public class UpdateStudentDailyTrackingDtoValidator : AbstractValidator<UpdateStudentDailyTrackingDto>
{
    public UpdateStudentDailyTrackingDtoValidator()
    {
        RuleFor(x => x.AttendanceStatus)
            .NotEmpty().WithMessage("Attendance status is required")
            .Must(BeValidAttendanceStatus).WithMessage("Invalid attendance status");

        RuleFor(x => x.WaterTakenCount)
            .GreaterThanOrEqualTo(0).WithMessage("Water count cannot be negative");
    }

    private bool BeValidAttendanceStatus(string status)
    {
        return status is "Present" or "Absent" or "Late" or "Excused";
    }
}
