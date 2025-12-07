using Microsoft.AspNetCore.Identity;

namespace NanoKids.Infrastructure.Identity;

/// <summary>
/// Application role extending ASP.NET Core Identity.
/// Stored per-tenant in each tenant's database.
/// </summary>
public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    
    public ApplicationRole() : base() { }
    
    public ApplicationRole(string roleName) : base(roleName) { }
}

/// <summary>
/// Predefined tenant-level role names.
/// </summary>
public static class ApplicationRoles
{
    public const string TenantAdmin = "TenantAdmin";
    public const string BranchManager = "BranchManager";
    public const string Teacher = "Teacher";
    public const string Staff = "Staff";
}
