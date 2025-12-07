using Microsoft.AspNetCore.Identity;

namespace NanoKids.Infrastructure.Identity;

/// <summary>
/// User for the master tenant store database.
/// Used by SuperAdmin and CustomerServices staff to manage tenants.
/// </summary>
public class MasterUser : IdentityUser<Guid>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}

/// <summary>
/// Role for the master tenant store database.
/// </summary>
public class MasterRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    
    public MasterRole() : base() { }
    
    public MasterRole(string roleName) : base(roleName) { }
    public MasterRole(string roleName, string description) : base(roleName) 
    { 
        Description = description;
    }
}

/// <summary>
/// Predefined roles for master database users.
/// </summary>
public static class MasterRoles
{
    /// <summary>
    /// Full access to all system features. Can manage tenants, subscriptions, and system settings.
    /// </summary>
    public const string SuperAdmin = "SuperAdmin";
    
    /// <summary>
    /// Customer support staff. Can view tenants, assist with issues, but limited write access.
    /// </summary>
    public const string CustomerServices = "CustomerServices";
    
    public static readonly string[] All = [SuperAdmin, CustomerServices];
}
