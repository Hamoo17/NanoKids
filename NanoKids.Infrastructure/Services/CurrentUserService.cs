namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Scoped service to hold the current user context.
/// Populated from JWT claims during authentication.
/// </summary>
public class CurrentUserService
{
    /// <summary>
    /// The current user's ID (from JWT sub claim).
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// The current user's email address.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// The current user's full name.
    /// </summary>
    public string? FullName { get; set; }

    /// <summary>
    /// The current user's roles.
    /// </summary>
    public List<string> Roles { get; set; } = new();

    /// <summary>
    /// The current user's branch ID (null for Tenant Admins with access to all branches).
    /// </summary>
    public Guid? BranchId { get; set; }

    /// <summary>
    /// Whether the user is authenticated.
    /// </summary>
    public bool IsAuthenticated => UserId.HasValue;

    /// <summary>
    /// Whether the user has access to all branches (Tenant Admin).
    /// </summary>
    public bool HasAllBranchAccess => BranchId is null && IsTenantUser;

    /// <summary>
    /// Whether the user has a specific role.
    /// </summary>
    public bool IsInRole(string role) => Roles.Contains(role, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Whether the user is a master user (SuperAdmin or CustomerServices).
    /// </summary>
    public bool IsMasterUser => IsInRole("SuperAdmin") || IsInRole("CustomerServices");

    /// <summary>
    /// Whether the user is a tenant user (TenantAdmin, BranchManager, Staff).
    /// </summary>
    public bool IsTenantUser => !IsMasterUser && IsAuthenticated;
}
