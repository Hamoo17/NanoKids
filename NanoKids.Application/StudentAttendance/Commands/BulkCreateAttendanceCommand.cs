using NanoKids.Application.StudentAttendance.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentAttendance.Commands;

public record BulkCreateAttendanceCommand(BulkAttendanceDto Dto);

public class BulkCreateAttendanceCommandHandler
{
    private readonly IStudentAttendanceRepository _repository;
    private readonly IStudentRepository _studentRepository;

    public BulkCreateAttendanceCommandHandler(
        IStudentAttendanceRepository repository,
        IStudentRepository studentRepository)
    {
        _repository = repository;
        _studentRepository = studentRepository;
    }

    public async Task<List<StudentAttendanceDto>> Handle(
        BulkCreateAttendanceCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;
        var results = new List<StudentAttendanceDto>();

        foreach (var entry in dto.Entries)
        {
            // Check if attendance already exists
            var exists = await _repository.AttendanceExistsForDateAsync(
                entry.StudentId, 
                dto.Date, 
                null, 
                cancellationToken);

            if (exists)
                continue; // Skip if already exists

            var attendance = new Core.Entities.StudentAttendance
            {
                Id = Guid.NewGuid(),
                StudentId = entry.StudentId,
                Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
                Check_in_time = entry.CheckInTime,
                Check_out_time = entry.CheckOutTime,
                Attendance_Status = entry.AttendanceStatus,
                Reason = entry.Reason,
                BranchId = dto.BranchId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(attendance, cancellationToken);

            results.Add(new StudentAttendanceDto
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
            });
        }

        return results;
    }
}
