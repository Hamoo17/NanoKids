namespace NanoKids.Application.Auth.DTOs;

/// <summary>
/// Request to login as a tenant user.
/// </summary>
public record TenantLoginRequest
{
    public required string Email { get; init; }
    public required string Password { get; init; }
}

/// <summary>
/// Response after successful tenant user login.
/// </summary>
public record TenantLoginResponse
{
    public required string Token { get; init; }
    public required string RefreshToken { get; init; }
    public required Guid UserId { get; init; }
    public required string Email { get; init; }
    public required string FullName { get; init; }
    public required List<string> Roles { get; init; }
    public Guid? BranchId { get; init; }
    public required string TenantId { get; init; }
    public required string TenantName { get; init; }
}

/// <summary>
/// Request to refresh tenant access token.
/// </summary>
public record TenantRefreshTokenRequest
{
    public required string Token { get; init; }
    public required string RefreshToken { get; init; }
}

/// <summary>
/// Request to register a new tenant user.
/// </summary>
public record RegisterTenantUserRequest
{
    public required string Email { get; init; }
    public required string Password { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required List<string> Roles { get; init; }
    public Guid? BranchId { get; init; }
}

/// <summary>
/// Request to change a tenant user's password.
/// </summary>
public record ChangeTenantPasswordRequest
{
    public required string CurrentPassword { get; init; }
    public required string NewPassword { get; init; }
}

/// <summary>
/// Response with tenant user details.
/// </summary>
public record TenantUserResponse
{
    public required Guid Id { get; init; }
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string FullName { get; init; }
    public required List<string> Roles { get; init; }
    public Guid? BranchId { get; init; }
    public required bool IsActive { get; init; }
    public required DateTime CreatedAt { get; init; }
}
