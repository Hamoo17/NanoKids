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

    // Parent/Guardian info
    public string? ParentName { get; set; }
    public string? ParentPhone { get; set; }
    public string? ParentEmail { get; set; }
    public string? EmergencyContact { get; set; }

    // Class assignment
    public Guid? ClassId { get; set; }
    public Class? Class { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}

public enum Gender
{
    Male,
    Female
}
