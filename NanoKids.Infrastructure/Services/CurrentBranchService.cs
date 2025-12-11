namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Scoped service to hold the current branch context.
/// Populated by middleware from JWT claims or headers.
/// Used by ApplicationDbContext for global query filters.
/// </summary>
public class CurrentBranchService
{
    /// <summary>
    /// The currently selected branch ID for the request.
    /// Null if user has access to all branches (Tenant Admin).
    /// </summary>
    public Guid? BranchId { get; set; }

    /// <summary>
    /// List of selected branch IDs for multi-branch filtering.
    /// Empty or null if all branches are selected.
    /// </summary>
    public List<Guid>? BranchIds { get; set; }

    /// <summary>
    /// Whether the current user has access to all branches.
    /// </summary>
    public bool HasAllBranchAccess => BranchId is null || (BranchIds is null || BranchIds.Count == 0);

    /// <summary>
    /// Whether multiple branches are selected for filtering.
    /// </summary>
    public bool HasMultipleBranches => BranchIds is not null && BranchIds.Count > 1;
}
