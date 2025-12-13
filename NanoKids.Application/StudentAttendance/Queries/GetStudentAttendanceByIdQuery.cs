using NanoKids.Application.StudentAttendance.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentAttendance.Queries;

public record GetStudentAttendanceByIdQuery(Guid Id);

public class GetStudentAttendanceByIdQueryHandler
{
    private readonly IStudentAttendanceRepository _repository;

    public GetStudentAttendanceByIdQueryHandler(IStudentAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentAttendanceDto?> Handle(
        GetStudentAttendanceByIdQuery query, 
        CancellationToken cancellationToken = default)
    {
        var attendance = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (attendance == null)
            return null;

        return new StudentAttendanceDto
        {
            Id = attendance.Id,
            StudentId = attendance.StudentId,
            StudentName = attendance.Student.FullName,
            BranchId = attendance.BranchId,
            BranchName = attendance.Branch.Name,
            Date = attendance.Date,
            CheckInTime = attendance.Check_in_time,
            CheckOutTime = attendance.Check_out_time,
            AttendanceStatus = attendance.Attendance_Status.ToString(),
            Reason = attendance.Reason,
            ClassId = attendance.Student.ClassId,
            ClassName = attendance.Student.Class?.Name,
            LevelId = attendance.Student.LevelId,
            LevelName = attendance.Student.Level?.Name,
            CreatedAt = attendance.CreatedAt,
            UpdatedAt = attendance.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
