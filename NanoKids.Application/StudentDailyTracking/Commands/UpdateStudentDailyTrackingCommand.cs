using NanoKids.Application.StudentDailyTracking.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentDailyTracking.Commands;

public record UpdateStudentDailyTrackingCommand(Guid Id, UpdateStudentDailyTrackingDto Dto);

public class UpdateStudentDailyTrackingCommandHandler
{
    private readonly IStudentDailyTrackingRepository _repository;

    public UpdateStudentDailyTrackingCommandHandler(IStudentDailyTrackingRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentDailyTrackingDto?> Handle(
        UpdateStudentDailyTrackingCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var tracking = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (tracking == null)
            return null;

        // Update properties
        tracking.AttendanceStatus = Enum.Parse<AttendanceStatus>(dto.AttendanceStatus);
        tracking.CheckInTime = string.IsNullOrEmpty(dto.CheckInTime) ? null : TimeSpan.Parse(dto.CheckInTime);
        tracking.CheckOutTime = string.IsNullOrEmpty(dto.CheckOutTime) ? null : TimeSpan.Parse(dto.CheckOutTime);
        tracking.Meals = dto.Meals;
        tracking.Medicine = dto.Medicine;
        tracking.Activities = dto.Activities;
        tracking.ToiletVisits = dto.ToiletVisits;
        tracking.Mood = dto.Mood;
        tracking.Behavior = dto.Behavior;
        tracking.WaterTakenCount = dto.WaterTakenCount;
        tracking.NapTime = string.IsNullOrEmpty(dto.NapTime) ? null : TimeSpan.Parse(dto.NapTime);
        tracking.Notes = dto.Notes;
        tracking.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(tracking, cancellationToken);

        return new StudentDailyTrackingDto
        {
            Id = updated.Id,
            StudentId = updated.StudentId,
            StudentName = $"{updated.Student.FirstName} {updated.Student.LastName}",
            TrackingDate = updated.TrackingDate,
            AttendanceStatus = updated.AttendanceStatus.ToString(),
            CheckInTime = updated.CheckInTime?.ToString(@"hh\:mm"),
            CheckOutTime = updated.CheckOutTime?.ToString(@"hh\:mm"),
            Meals = updated.Meals,
            Medicine = updated.Medicine,
            Activities = updated.Activities,
            ToiletVisits = updated.ToiletVisits,
            Mood = updated.Mood,
            Behavior = updated.Behavior,
            WaterTakenCount = updated.WaterTakenCount,
            NapTime = updated.NapTime?.ToString(@"hh\:mm"),
            Notes = updated.Notes,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
