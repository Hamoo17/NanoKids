namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a level/grade within a branch.
/// </summary>
public class Level : BranchScopedEntity
{
    public string Name { get; set; } = null!;

    // Navigation property - one level has many classes
    public ICollection<Class> Classes { get; set; } = [];
    //navigation property - one level has many students
    public ICollection<Student> Students { get; set; } = [];
}
