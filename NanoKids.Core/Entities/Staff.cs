namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a staff member (teacher, manager, etc.) in a branch.
/// </summary>
public class Staff : BranchScopedEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public StaffRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? HireDate { get; set; }

    // Link to Identity user (optional - staff may or may not have system access)
    public Guid? UserId { get; set; }

    // Classes assigned to this staff member
    public ICollection<Class> Classes { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}";
}

public enum StaffRole
{
    Teacher,
    Assistant,
    BranchManager,
    Admin
}
