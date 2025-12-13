using NanoKids.Application.StudentAttendance.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentAttendance.Commands;

public record CreateStudentAttendanceCommand(CreateStudentAttendanceDto Dto);

public class CreateStudentAttendanceCommandHandler
{
    private readonly IStudentAttendanceRepository _repository;
    private readonly IStudentRepository _studentRepository;

    public CreateStudentAttendanceCommandHandler(
        IStudentAttendanceRepository repository,
        IStudentRepository studentRepository)
    {
        _repository = repository;
        _studentRepository = studentRepository;
    }

    public async Task<StudentAttendanceDto> Handle(
        CreateStudentAttendanceCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Validate student exists
        var studentExists = await _studentRepository.ExistsAsync(dto.StudentId, cancellationToken);
        if (!studentExists)
            throw new InvalidOperationException("Student not found");

        // Check if attendance already exists for this date
        var existingAttendance = await _repository.AttendanceExistsForDateAsync(
            dto.StudentId, 
            dto.Date, 
            null, 
            cancellationToken);
        
        if (existingAttendance)
            throw new InvalidOperationException($"Attendance record already exists for this student on {dto.Date:yyyy-MM-dd}");

        var attendance = new Core.Entities.StudentAttendance
        {
            Id = Guid.NewGuid(),
            StudentId = dto.StudentId,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            Check_in_time = dto.CheckInTime,
            Check_out_time = dto.CheckOutTime,
            Attendance_Status = dto.AttendanceStatus,
            Reason = dto.Reason,
            BranchId = dto.BranchId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(attendance, cancellationToken);

        return new StudentAttendanceDto
        {
            Id = created.Id,
            StudentId = created.StudentId,
            StudentName = created.Student.FullName,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            Date = created.Date,
            CheckInTime = created.Check_in_time,
            CheckOutTime = created.Check_out_time,
            AttendanceStatus = created.Attendance_Status.ToString(),
            Reason = created.Reason,
            ClassId = created.Student.ClassId,
            ClassName = created.Student.Class?.Name,
            LevelId = created.Student.LevelId,
            LevelName = created.Student.Level?.Name,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
