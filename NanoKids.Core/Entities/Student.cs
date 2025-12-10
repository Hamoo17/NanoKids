namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a student enrolled in a branch.
/// Subject to subscription limits based on tenant plan.
/// </summary>
public class Student : BranchScopedEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EnrollmentDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }

    // Parent relationship
    public Guid? ParentId { get; set; }
    public Parent? Parent { get; set; }
    //Level assignment
    public Guid? LevelId { get; set; }
    public Level? Level { get; set; }   
    // Class assignment
    public Guid? ClassId { get; set; }
    public Class? Class { get; set; }
    //Bus assignment
    public Guid? BusId { get; set; }
    public Bus? Bus { get; set; }
    // Period information
    public string? Period { get; set; }
    public string? Address { get; set; }

    // Navigation properties
  
    public ICollection<StudentAssessment> StudentAssessments { get; set; } = [];
    public ICollection<StudentDailyTracking> DailyTrackings { get; set; } = [];
    public ICollection<StudentAttendance> StudentAttendances { get; set; } = [];
    public ICollection<StudentSubscription> Subscriptions { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}";
}

public enum Gender
{
    Male,
    Female
}
