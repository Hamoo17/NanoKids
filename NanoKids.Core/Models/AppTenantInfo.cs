using Finbuckle.MultiTenant.Abstractions;

namespace NanoKids.Core.Models;

/// <summary>
/// Custom tenant info extending Finbuckle's TenantInfo with NanoKids-specific properties.
/// Stored in the central TenantStoreDbContext.
/// </summary>
public record AppTenantInfo(string Id, string Identifier, string? Name = null) : TenantInfo(Id, Identifier, Name)
{
    /// <summary>
    /// Connection string to the tenant's dedicated database.
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// Optional parent tenant ID for hierarchical tenant structures.
    /// </summary>
    public string? ParentId { get; set; }

    /// <summary>
    /// Tenant status (Active, Suspended, Cancelled).
    /// </summary>
    public TenantStatus Status { get; set; } = TenantStatus.Active;

    /// <summary>
    /// Date when the tenant was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Contact email for the tenant administrator.
    /// </summary>
    public string? AdminEmail { get; set; }
}

public enum TenantStatus
{
    Active,
    Suspended,
    Cancelled
}
