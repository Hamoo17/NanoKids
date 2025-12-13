using NanoKids.Application.StudentDailyTracking.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentDailyTracking.Queries;

public record GetStudentDailyTrackingByIdQuery(Guid Id);

public class GetStudentDailyTrackingByIdQueryHandler
{
    private readonly IStudentDailyTrackingRepository _repository;

    public GetStudentDailyTrackingByIdQueryHandler(IStudentDailyTrackingRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentDailyTrackingDto?> Handle(
        GetStudentDailyTrackingByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var tracking = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (tracking == null)
            return null;

        return new StudentDailyTrackingDto
        {
            Id = tracking.Id,
            StudentId = tracking.StudentId,
            StudentName = $"{tracking.Student.FirstName} {tracking.Student.LastName}",
            TrackingDate = tracking.TrackingDate,
            AttendanceStatus = tracking.AttendanceStatus.ToString(),
            CheckInTime = tracking.CheckInTime?.ToString(@"hh\:mm"),
            CheckOutTime = tracking.CheckOutTime?.ToString(@"hh\:mm"),
            Meals = tracking.Meals,
            Medicine = tracking.Medicine,
            Activities = tracking.Activities,
            ToiletVisits = tracking.ToiletVisits,
            Mood = tracking.Mood,
            Behavior = tracking.Behavior,
            WaterTakenCount = tracking.WaterTakenCount,
            NapTime = tracking.NapTime?.ToString(@"hh\:mm"),
            Notes = tracking.Notes,
            BranchId = tracking.BranchId,
            BranchName = tracking.Branch.Name,
            CreatedAt = tracking.CreatedAt,
            UpdatedAt = tracking.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
