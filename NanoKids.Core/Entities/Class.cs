namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a class/group of students within a branch.
/// </summary>
public class Class : BranchScopedEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int Capacity { get; set; }
    public AgeGroup AgeGroup { get; set; }
    public bool IsActive { get; set; } = true;

    // Level relationship
    public Guid? LevelId { get; set; }
    public Level? Level { get; set; }

    // Assigned teacher
    public Guid? TeacherId { get; set; }
    public Staff? Teacher { get; set; }

    // Students in this class
    public ICollection<Student> Students { get; set; } = [];
}

public enum AgeGroup
{
    Infant,      // 0-1 years
    Toddler,     // 1-2 years
    PreSchool,   // 2-4 years
    Kindergarten // 4-6 years
}
