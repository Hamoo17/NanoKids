namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a student assessment record within a branch.
/// </summary>
public class StudentAssessment : BranchScopedEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public DateTime Date { get; set; }
    public Guid AssessmentTypeId { get; set; }
    public AssessmentType AssessmentType { get; set; } = null!;

    public string? Notes { get; set; }

    // Navigation property for assessment details
    public ICollection<StudentAssessmentDetail> AssessmentDetails { get; set; } = [];
}
