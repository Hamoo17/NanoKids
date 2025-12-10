namespace NanoKids.Core.Entities;

/// <summary>
/// Represents detailed scores for each indicator in a student assessment within a branch.
/// </summary>
public class StudentAssessmentDetail : BranchScopedEntity
{
    public Guid AssessmentId { get; set; }
    public StudentAssessment Assessment { get; set; } = null!;

    public Guid IndicatorId { get; set; }
    public AssessmentIndicator Indicator { get; set; } = null!;

    public decimal Score { get; set; }
    public string? Comments { get; set; }
}
