using Finbuckle.MultiTenant.Abstractions;
using NanoKids.Core.Models;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Scoped service to hold the current tenant context.
/// Wraps IMultiTenantContextAccessor for easier access.
/// </summary>
public class CurrentTenantService
{
    private readonly IMultiTenantContextAccessor<AppTenantInfo> _accessor;

    public CurrentTenantService(IMultiTenantContextAccessor<AppTenantInfo> accessor)
    {
        _accessor = accessor;
    }

    /// <summary>
    /// The current tenant information.
    /// </summary>
    public AppTenantInfo? TenantInfo => _accessor.MultiTenantContext?.TenantInfo;

    /// <summary>
    /// The current tenant ID.
    /// </summary>
    public string? TenantId => TenantInfo?.Id;

    /// <summary>
    /// The current tenant identifier (subdomain).
    /// </summary>
    public string? TenantIdentifier => TenantInfo?.Identifier;

    /// <summary>
    /// The current tenant name.
    /// </summary>
    public string? TenantName => TenantInfo?.Name;

    /// <summary>
    /// Whether a tenant context is available.
    /// </summary>
    public bool HasTenant => TenantInfo is not null;

    /// <summary>
    /// The current tenant's connection string.
    /// </summary>
    public string? ConnectionString => TenantInfo?.ConnectionString;
}
