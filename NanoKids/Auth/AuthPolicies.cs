namespace NanoKids.Api.Auth;

/// <summary>
/// Authorization policy names used throughout the application.
/// </summary>
public static class AuthPolicies
{
    /// <summary>
    /// Full access to all tenant management operations.
    /// Required role: SuperAdmin
    /// </summary>
    public const string TenantFullAccess = "TenantFullAccess";
    
    /// <summary>
    /// Read-only access to tenant information.
    /// Required roles: SuperAdmin OR CustomerServices
    /// </summary>
    public const string TenantReadAccess = "TenantReadAccess";
    
    /// <summary>
    /// Access to modify tenant status (activate, suspend, cancel).
    /// Required role: SuperAdmin
    /// </summary>
    public const string TenantStatusManagement = "TenantStatusManagement";
    
    /// <summary>
    /// Access to permanently delete tenants.
    /// Required role: SuperAdmin
    /// </summary>
    public const string TenantDelete = "TenantDelete";
    
    /// <summary>
    /// Access to manage master users (SuperAdmin, CustomerServices).
    /// Required role: SuperAdmin
    /// </summary>
    public const string MasterUserManagement = "MasterUserManagement";
}
