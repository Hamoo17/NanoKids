using Microsoft.AspNetCore.Identity;

namespace NanoKids.Infrastructure.Identity;

/// <summary>
/// Application user extending ASP.NET Core Identity.
/// Stored per-tenant in each tenant's database.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Optional link to a Branch for branch-scoped users (Branch Managers, Staff).
    /// Null for Tenant Admins who can access all branches.
    /// </summary>
    public Guid? BranchId { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
