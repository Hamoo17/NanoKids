namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a role within a branch.
/// </summary>
public class Role : BranchScopedEntity
{
    public string RoleName { get; set; } = null!;

    // Navigation property - one role can be assigned to many staff members
    public ICollection<Staff> StaffMembers { get; set; } = [];
}
