using NanoKids.Application.StudentDailyTracking.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentDailyTracking.Commands;

public record CreateStudentDailyTrackingCommand(CreateStudentDailyTrackingDto Dto);

public class CreateStudentDailyTrackingCommandHandler
{
    private readonly IStudentDailyTrackingRepository _repository;

    public CreateStudentDailyTrackingCommandHandler(IStudentDailyTrackingRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentDailyTrackingDto> Handle(
        CreateStudentDailyTrackingCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Check if tracking already exists for this student on this date
        var exists = await _repository.TrackingExistsForDateAsync(
            dto.StudentId,
            dto.TrackingDate,
            null,
            cancellationToken);

        if (exists)
            throw new InvalidOperationException($"Tracking record already exists for this student on {dto.TrackingDate:yyyy-MM-dd}");

        var tracking = new Core.Entities.StudentDailyTracking
        {
            Id = Guid.NewGuid(),
            StudentId = dto.StudentId,
            TrackingDate = dto.TrackingDate,
            AttendanceStatus = Enum.Parse<AttendanceStatus>(dto.AttendanceStatus),
            CheckInTime = string.IsNullOrEmpty(dto.CheckInTime) ? null : TimeSpan.Parse(dto.CheckInTime),
            CheckOutTime = string.IsNullOrEmpty(dto.CheckOutTime) ? null : TimeSpan.Parse(dto.CheckOutTime),
            Meals = dto.Meals,
            Medicine = dto.Medicine,
            Activities = dto.Activities,
            ToiletVisits = dto.ToiletVisits,
            Mood = dto.Mood,
            Behavior = dto.Behavior,
            WaterTakenCount = dto.WaterTakenCount,
            NapTime = string.IsNullOrEmpty(dto.NapTime) ? null : TimeSpan.Parse(dto.NapTime),
            Notes = dto.Notes,
            BranchId = dto.BranchId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(tracking, cancellationToken);

        return new StudentDailyTrackingDto
        {
            Id = created.Id,
            StudentId = created.StudentId,
            StudentName = $"{created.Student.FirstName} {created.Student.LastName}",
            TrackingDate = created.TrackingDate,
            AttendanceStatus = created.AttendanceStatus.ToString(),
            CheckInTime = created.CheckInTime?.ToString(@"hh\:mm"),
            CheckOutTime = created.CheckOutTime?.ToString(@"hh\:mm"),
            Meals = created.Meals,
            Medicine = created.Medicine,
            Activities = created.Activities,
            ToiletVisits = created.ToiletVisits,
            Mood = created.Mood,
            Behavior = created.Behavior,
            WaterTakenCount = created.WaterTakenCount,
            NapTime = created.NapTime?.ToString(@"hh\:mm"),
            Notes = created.Notes,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
