namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a parent/guardian of students within a branch.
/// </summary>
public class Parent : BranchScopedEntity
{
    public string FatherName { get; set; } = null!;
    public string? FatherPhone { get; set; }
    public string? FatherEmail { get; set; }
    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    public string? Address { get; set; }
    public ParentStatus ParentStatus { get; set; } = ParentStatus.Active;

    // Navigation properties
    public ICollection<Student> Students { get; set; } = [];
}

public enum ParentStatus
{
    Active,
    Inactive,
    Suspended
}
