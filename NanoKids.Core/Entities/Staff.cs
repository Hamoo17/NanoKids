namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a staff member (teacher, manager, etc.) in a branch.
/// </summary>
public class Staff : BranchScopedEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Phone { get; set; }
    public DateTime? HireDate { get; set; }
    public decimal BaseSalary { get; set; }
    public string? DeviceUserID { get; set; }
    public bool IsActive { get; set; } = true;
    public TimeSpan? WorkStartTime { get; set; }
    public TimeSpan? WorkEndTime { get; set; }
    public int GracePeriod { get; set; }
    public bool Show_salary { get; set; }
    public bool Show_attend { get; set; }
    public bool Show_Leave { get; set; }
    public int Work_days { get; set; }

    // Role relationship
    public Guid? RoleID { get; set; }
    public Role? Role { get; set; }

    // Link to Identity user (optional - staff may or may not have system access)
    public Guid? UserId { get; set; }

    // Navigation properties
    public ICollection<Class> Classes { get; set; } = [];
    public ICollection<StaffAttendance> Attendances { get; set; } = [];
    public ICollection<StaffRewardsPenalties> RewardsPenalties { get; set; } = [];
    
    public string FullName => $"{FirstName} {LastName}";
}


