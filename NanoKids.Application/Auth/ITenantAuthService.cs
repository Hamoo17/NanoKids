using NanoKids.Application.Auth.DTOs;

namespace NanoKids.Application.Auth;

/// <summary>
/// Service for tenant-scoped authentication operations.
/// </summary>
public interface ITenantAuthService
{
    /// <summary>
    /// Login as a tenant user.
    /// </summary>
    Task<TenantLoginResponse> LoginAsync(TenantLoginRequest request);

    /// <summary>
    /// Refresh access token using refresh token.
    /// </summary>
    Task<TenantLoginResponse> RefreshTokenAsync(TenantRefreshTokenRequest request);

    /// <summary>
    /// Register a new tenant user.
    /// </summary>
    Task<TenantUserResponse> RegisterUserAsync(RegisterTenantUserRequest request);

    /// <summary>
    /// Get all tenant users (paginated).
    /// </summary>
    Task<(List<TenantUserResponse> Users, int TotalCount)> GetUsersAsync(int page, int pageSize);

    /// <summary>
    /// Get tenant user by ID.
    /// </summary>
    Task<TenantUserResponse?> GetUserByIdAsync(Guid userId);

    /// <summary>
    /// Change user password.
    /// </summary>
    Task ChangePasswordAsync(Guid userId, ChangeTenantPasswordRequest request);

    /// <summary>
    /// Deactivate a tenant user.
    /// </summary>
    Task DeactivateUserAsync(Guid userId);

    /// <summary>
    /// Activate a tenant user.
    /// </summary>
    Task ActivateUserAsync(Guid userId);
}
