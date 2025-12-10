namespace NanoKids.Core.Entities;

/// <summary>
/// Represents staff attendance tracking within a branch.
/// </summary>
public class StaffAttendance : BranchScopedEntity
{
    public Guid StaffID { get; set; }
    public Staff Staff { get; set; } = null!;
    public DateTime AttendanceDate { get; set; }
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public StaffAttendanceStatus AttendanceStatus { get; set; }
    public string? Source { get; set; }
    public string? Notes { get; set; }
}

public enum StaffAttendanceStatus
{
    Present,
    Absent,
    Late,
    Excused,
    OnLeave
}
