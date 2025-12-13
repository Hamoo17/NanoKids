using NanoKids.Core.Entities;

namespace NanoKids.Application.StudentAttendance.DTOs;

/// <summary>
/// DTO for returning StudentAttendance data.
/// </summary>
public record StudentAttendanceDto
{
    public Guid Id { get; init; }
    public Guid StudentId { get; init; }
    public string StudentName { get; init; } = null!;
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    public DateTime Date { get; init; }
    public TimeSpan? CheckInTime { get; init; }
    public TimeSpan? CheckOutTime { get; init; }
    public string AttendanceStatus { get; init; } = null!;
    public string? Reason { get; init; }
    
    // Student details for filtering
    public Guid? ClassId { get; init; }
    public string? ClassName { get; init; }
    public Guid? LevelId { get; init; }
    public string? LevelName { get; init; }
    
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new StudentAttendance record.
/// </summary>
public record CreateStudentAttendanceDto
{
    public Guid StudentId { get; init; }
    public DateTime Date { get; init; }
    public TimeSpan? CheckInTime { get; init; }
    public TimeSpan? CheckOutTime { get; init; }
    public AttendanceStatus AttendanceStatus { get; init; }
    public string? Reason { get; init; }
    public Guid BranchId { get; init; }
}

/// <summary>
/// DTO for updating an existing StudentAttendance record.
/// </summary>
public record UpdateStudentAttendanceDto
{
    public TimeSpan? CheckInTime { get; init; }
    public TimeSpan? CheckOutTime { get; init; }
    public AttendanceStatus AttendanceStatus { get; init; }
    public string? Reason { get; init; }
}

/// <summary>
/// DTO for bulk attendance marking (all students in a class/level).
/// </summary>
public record BulkAttendanceDto
{
    public DateTime Date { get; init; }
    public Guid BranchId { get; init; }
    public Guid? ClassId { get; init; }
    public Guid? LevelId { get; init; }
    public List<StudentAttendanceEntry> Entries { get; init; } = [];
}

public record StudentAttendanceEntry
{
    public Guid StudentId { get; init; }
    public AttendanceStatus AttendanceStatus { get; init; }
    public TimeSpan? CheckInTime { get; init; }
    public TimeSpan? CheckOutTime { get; init; }
    public string? Reason { get; init; }
}
