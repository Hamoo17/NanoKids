namespace NanoKids.Application.StudentDailyTracking.DTOs;

/// <summary>
/// DTO for returning StudentDailyTracking data.
/// </summary>
public record StudentDailyTrackingDto
{
    public Guid Id { get; init; }
    public Guid StudentId { get; init; }
    public string StudentName { get; init; } = null!;
    public DateTime TrackingDate { get; init; }
    public string AttendanceStatus { get; init; } = null!;
    public string? CheckInTime { get; init; }
    public string? CheckOutTime { get; init; }
    public string? Meals { get; init; }
    public string? Medicine { get; init; }
    public string? Activities { get; init; }
    public string? ToiletVisits { get; init; }
    public string? Mood { get; init; }
    public string? Behavior { get; init; }
    public int WaterTakenCount { get; init; }
    public string? NapTime { get; init; }
    public string? Notes { get; init; }
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new StudentDailyTracking record.
/// </summary>
public record CreateStudentDailyTrackingDto
{
    public Guid StudentId { get; init; }
    public DateTime TrackingDate { get; init; }
    public string AttendanceStatus { get; init; } = "Present";
    public string? CheckInTime { get; init; }
    public string? CheckOutTime { get; init; }
    public string? Meals { get; init; }
    public string? Medicine { get; init; }
    public string? Activities { get; init; }
    public string? ToiletVisits { get; init; }
    public string? Mood { get; init; }
    public string? Behavior { get; init; }
    public int WaterTakenCount { get; init; }
    public string? NapTime { get; init; }
    public string? Notes { get; init; }
    public Guid BranchId { get; init; }
}

/// <summary>
/// DTO for updating an existing StudentDailyTracking record.
/// </summary>
public record UpdateStudentDailyTrackingDto
{
    public string AttendanceStatus { get; init; } = "Present";
    public string? CheckInTime { get; init; }
    public string? CheckOutTime { get; init; }
    public string? Meals { get; init; }
    public string? Medicine { get; init; }
    public string? Activities { get; init; }
    public string? ToiletVisits { get; init; }
    public string? Mood { get; init; }
    public string? Behavior { get; init; }
    public int WaterTakenCount { get; init; }
    public string? NapTime { get; init; }
    public string? Notes { get; init; }
}
