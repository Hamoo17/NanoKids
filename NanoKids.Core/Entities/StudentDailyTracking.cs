namespace NanoKids.Core.Entities;

/// <summary>
/// Represents daily tracking information for a student within a branch.
/// </summary>
public class StudentDailyTracking : BranchScopedEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public DateTime TrackingDate { get; set; }
    public AttendanceStatus AttendanceStatus { get; set; }
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public string? Meals { get; set; }
    public string? Medicine { get; set; }
    public string? Activities { get; set; }
     public string? ToiletVisits { get; set; }
    public string? Mood { get; set; }
    public string? Behavior { get; set; }
    public int WaterTakenCount { get; set; }
    public TimeSpan? NapTime { get; set; }
    public string? Notes { get; set; }
}
