using NanoKids.Core.Models;

namespace NanoKids.Application.Tenants.DTOs;

/// <summary>
/// DTO for creating a new tenant.
/// </summary>
public record CreateTenantRequest
{
    /// <summary>
    /// Unique identifier for subdomain/resolution (e.g., "happykids" for happykids.nanokids.com).
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// Display name of the tenant (e.g., "Happy Kids Nursery").
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Admin email for the tenant (will be used to create the first admin user).
    /// </summary>
    public required string AdminEmail { get; init; }

    /// <summary>
    /// Optional custom connection string. If not provided, one will be generated.
    /// </summary>
    public string? ConnectionString { get; init; }

    /// <summary>
    /// Initial subscription plan ID.
    /// </summary>
    public string PlanId { get; init; } = "starter";

    /// <summary>
    /// Maximum number of active students allowed.
    /// </summary>
    public int StudentLimit { get; init; } = 50;

    /// <summary>
    /// Maximum number of branches allowed (default: 1).
    /// </summary>
    public int BranchLimit { get; init; } = 1;
}

/// <summary>
/// DTO for updating an existing tenant.
/// </summary>
public record UpdateTenantRequest
{
    /// <summary>
    /// Display name of the tenant.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Admin email for the tenant.
    /// </summary>
    public string? AdminEmail { get; init; }

    /// <summary>
    /// Tenant status.
    /// </summary>
    public TenantStatus? Status { get; init; }
}

/// <summary>
/// DTO for tenant response.
/// </summary>
public record TenantResponse
{
    public required string Id { get; init; }
    public required string Identifier { get; init; }
    public string? Name { get; init; }
    public string? AdminEmail { get; init; }
    public TenantStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
    public bool HasDatabase { get; init; }
}

/// <summary>
/// DTO for tenant list item (lighter than full response).
/// </summary>
public record TenantListItem
{
    public required string Id { get; init; }
    public required string Identifier { get; init; }
    public string? Name { get; init; }
    public TenantStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
}

/// <summary>
/// DTO for tenant statistics.
/// </summary>
public record TenantStatsResponse
{
    public int TotalTenants { get; init; }
    public int ActiveTenants { get; init; }
    public int SuspendedTenants { get; init; }
    public int CancelledTenants { get; init; }
}
