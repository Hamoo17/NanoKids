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
    /// Whether the current user has access to all branches.
    /// </summary>
    public bool HasAllBranchAccess => BranchId is null;
}
