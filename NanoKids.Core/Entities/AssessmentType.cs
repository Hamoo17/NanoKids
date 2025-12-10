namespace NanoKids.Core.Entities;

/// <summary>
/// Represents an assessment type/category within a branch.
/// </summary>
public class AssessmentType : BranchScopedEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<AssessmentIndicator> AssessmentIndicators { get; set; } = [];
    public ICollection<StudentAssessment> StudentAssessments { get; set; } = [];
}
