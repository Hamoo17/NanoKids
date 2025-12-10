namespace NanoKids.Core.Entities;

/// <summary>
/// Represents detailed student attendance tracking within a branch.
/// </summary>
public class StudentAttendance : BranchScopedEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public DateTime Date { get; set; }
    public TimeSpan? Check_in_time { get; set; }
    public TimeSpan? Check_out_time { get; set; }
    public AttendanceStatus Attendance_Status { get; set; }
    public string? Reason { get; set; }
}

public enum AttendanceStatus
{
    Present,
    Absent,
    Late,
    Excused
}
