using NanoKids.Application.Common.Models;
using NanoKids.Application.StudentDailyTracking.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentDailyTracking.Queries;

public record GetStudentDailyTrackingsQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public Guid? StudentId { get; init; }
    public DateTime? TrackingDate { get; init; }
    public string? SearchTerm { get; init; }
}

public class GetStudentDailyTrackingsQueryHandler
{
    private readonly IStudentDailyTrackingRepository _repository;

    public GetStudentDailyTrackingsQueryHandler(IStudentDailyTrackingRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<StudentDailyTrackingDto>> Handle(
        GetStudentDailyTrackingsQuery query,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.StudentId,
            query.TrackingDate,
            query.SearchTerm,
            cancellationToken);

        var trackings = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.StudentId,
            query.TrackingDate,
            query.SearchTerm,
            cancellationToken);

        var items = trackings.Select(t => new StudentDailyTrackingDto
        {
            Id = t.Id,
            StudentId = t.StudentId,
            StudentName = $"{t.Student.FirstName} {t.Student.LastName}",
            TrackingDate = t.TrackingDate,
            AttendanceStatus = t.AttendanceStatus.ToString(),
            CheckInTime = t.CheckInTime?.ToString(@"hh\:mm"),
            CheckOutTime = t.CheckOutTime?.ToString(@"hh\:mm"),
            Meals = t.Meals,
            Medicine = t.Medicine,
            Activities = t.Activities,
            ToiletVisits = t.ToiletVisits,
            Mood = t.Mood,
            Behavior = t.Behavior,
            WaterTakenCount = t.WaterTakenCount,
            NapTime = t.NapTime?.ToString(@"hh\:mm"),
            Notes = t.Notes,
            BranchId = t.BranchId,
            BranchName = t.Branch.Name,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<StudentDailyTrackingDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
