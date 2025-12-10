namespace NanoKids.Core.Entities;

/// <summary>
/// Represents staff rewards and penalties within a branch.
/// </summary>
public class StaffRewardsPenalties : BranchScopedEntity
{
    public Guid StaffID { get; set; }
    public Staff Staff { get; set; } = null!;

    public RewardPenaltyType Type { get; set; }
    public decimal Amount { get; set; }
    public string? Reason { get; set; }
    public DateTime ActionDate { get; set; }
    public string? Notes { get; set; }
}

public enum RewardPenaltyType
{
    Reward,
    Penalty,
    Bonus,
    Deduction
}
