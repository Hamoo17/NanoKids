using NanoKids.Application.Common.Models;
using NanoKids.Application.StudentAttendance.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.StudentAttendance.Queries;

public record GetStudentAttendancesQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 25;
    public Guid? BranchId { get; init; }
    public Guid? StudentId { get; init; }
    public Guid? ClassId { get; init; }
    public Guid? LevelId { get; init; }
    public DateTime? Date { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public Core.Entities.AttendanceStatus? Status { get; init; }
    public string? SearchTerm { get; init; }
}

public class GetStudentAttendancesQueryHandler
{
    private readonly IStudentAttendanceRepository _repository;

    public GetStudentAttendancesQueryHandler(IStudentAttendanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<StudentAttendanceDto>> Handle(
        GetStudentAttendancesQuery query, 
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.StudentId,
            query.ClassId,
            query.LevelId,
            query.Date,
            query.FromDate,
            query.ToDate,
            query.Status,
            query.SearchTerm,
            cancellationToken);

        var attendances = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.StudentId,
            query.ClassId,
            query.LevelId,
            query.Date,
            query.FromDate,
            query.ToDate,
            query.Status,
            query.SearchTerm,
            cancellationToken);

        var items = attendances.Select(a => new StudentAttendanceDto
        {
            Id = a.Id,
            StudentId = a.StudentId,
            StudentName = a.Student.FullName,
            BranchId = a.BranchId,
            BranchName = a.Branch.Name,
            Date = a.Date,
            CheckInTime = a.Check_in_time,
            CheckOutTime = a.Check_out_time,
            AttendanceStatus = a.Attendance_Status.ToString(),
            Reason = a.Reason,
            ClassId = a.Student.ClassId,
            ClassName = a.Student.Class?.Name,
            LevelId = a.Student.LevelId,
            LevelName = a.Student.Level?.Name,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<StudentAttendanceDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
