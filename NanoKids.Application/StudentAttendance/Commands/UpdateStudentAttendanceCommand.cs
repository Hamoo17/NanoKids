using NanoKids.Application.StudentAttendance.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentAttendance.Commands;

public record UpdateStudentAttendanceCommand(Guid Id, UpdateStudentAttendanceDto Dto);

public class UpdateStudentAttendanceCommandHandler
{
    private readonly IStudentAttendanceRepository _repository;

    public UpdateStudentAttendanceCommandHandler(IStudentAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentAttendanceDto?> Handle(
        UpdateStudentAttendanceCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var attendance = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (attendance == null)
            return null;

        attendance.Check_in_time = dto.CheckInTime;
        attendance.Check_out_time = dto.CheckOutTime;
        attendance.Attendance_Status = dto.AttendanceStatus;
        attendance.Reason = dto.Reason;
        attendance.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(attendance, cancellationToken);

        return new StudentAttendanceDto
        {
            Id = updated.Id,
            StudentId = updated.StudentId,
            StudentName = updated.Student.FullName,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            Date = updated.Date,
            CheckInTime = updated.Check_in_time,
            CheckOutTime = updated.Check_out_time,
            AttendanceStatus = updated.Attendance_Status.ToString(),
            Reason = updated.Reason,
            ClassId = updated.Student.ClassId,
            ClassName = updated.Student.Class?.Name,
            LevelId = updated.Student.LevelId,
            LevelName = updated.Student.Level?.Name,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
