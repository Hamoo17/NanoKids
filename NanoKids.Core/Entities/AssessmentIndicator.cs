namespace NanoKids.Core.Entities;

/// <summary>
/// Represents an assessment indicator/criterion for a specific assessment type within a branch.
/// </summary>
public class AssessmentIndicator : BranchScopedEntity
{
    public Guid AssessmentTypeId { get; set; }
    public AssessmentType AssessmentType { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal MaxScore { get; set; }

    // Navigation property
    public ICollection<StudentAssessmentDetail> StudentAssessmentDetails { get; set; } = [];
}
