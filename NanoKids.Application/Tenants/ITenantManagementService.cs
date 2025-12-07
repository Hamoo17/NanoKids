using NanoKids.Application.Common.Models;
using NanoKids.Application.Tenants.DTOs;

namespace NanoKids.Application.Tenants;

/// <summary>
/// Service interface for tenant lifecycle management.
/// Used by SuperAdmin to manage all tenants in the SaaS platform.
/// </summary>
public interface ITenantManagementService
{
    /// <summary>
    /// Get all tenants with optional filtering.
    /// </summary>
    Task<Result<IEnumerable<TenantListItem>>> GetAllTenantsAsync(CancellationToken ct = default);

    /// <summary>
    /// Get tenant by ID.
    /// </summary>
    Task<Result<TenantResponse>> GetTenantByIdAsync(string tenantId, CancellationToken ct = default);

    /// <summary>
    /// Get tenant by identifier (subdomain).
    /// </summary>
    Task<Result<TenantResponse>> GetTenantByIdentifierAsync(string identifier, CancellationToken ct = default);

    /// <summary>
    /// Create a new tenant with database provisioning.
    /// </summary>
    Task<Result<TenantResponse>> CreateTenantAsync(CreateTenantRequest request, CancellationToken ct = default);

    /// <summary>
    /// Update tenant information.
    /// </summary>
    Task<Result<TenantResponse>> UpdateTenantAsync(string tenantId, UpdateTenantRequest request, CancellationToken ct = default);

    /// <summary>
    /// Suspend a tenant (disable access but keep data).
    /// </summary>
    Task<Result> SuspendTenantAsync(string tenantId, CancellationToken ct = default);

    /// <summary>
    /// Activate a suspended tenant.
    /// </summary>
    Task<Result> ActivateTenantAsync(string tenantId, CancellationToken ct = default);

    /// <summary>
    /// Cancel a tenant (mark as cancelled, data retained for grace period).
    /// </summary>
    Task<Result> CancelTenantAsync(string tenantId, CancellationToken ct = default);

    /// <summary>
    /// Permanently delete a tenant and its database.
    /// </summary>
    Task<Result> DeleteTenantAsync(string tenantId, CancellationToken ct = default);

    /// <summary>
    /// Get tenant statistics for dashboard.
    /// </summary>
    Task<Result<TenantStatsResponse>> GetTenantStatsAsync(CancellationToken ct = default);

    /// <summary>
    /// Provision (create and migrate) the database for a tenant.
    /// </summary>
    Task<Result> ProvisionTenantDatabaseAsync(string tenantId, int studentLimit = 50, int branchLimit = 1, CancellationToken ct = default);
}
