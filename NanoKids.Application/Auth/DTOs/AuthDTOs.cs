namespace NanoKids.Application.Auth.DTOs;

/// <summary>
/// Request for user login.
/// </summary>
public record LoginRequest(
    string Email,
    string Password
);

/// <summary>
/// Response after successful login.
/// </summary>
public record LoginResponse(
    string Token,
    string RefreshToken,
    DateTime ExpiresAt,
    UserInfo User
);

/// <summary>
/// Request to refresh access token.
/// </summary>
public record RefreshTokenRequest(
    string Token,
    string RefreshToken
);

/// <summary>
/// Basic user information included in auth responses.
/// </summary>
public record UserInfo(
    Guid Id,
    string Email,
    string? FirstName,
    string? LastName,
    IEnumerable<string> Roles
);

/// <summary>
/// Request to change password.
/// </summary>
public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);

/// <summary>
/// Request to create a new master user (SuperAdmin/CustomerServices).
/// </summary>
public record CreateMasterUserRequest(
    string Email,
    string Password,
    string? FirstName,
    string? LastName,
    string Role
);

/// <summary>
/// Response for master user details.
/// </summary>
public record MasterUserResponse(
    Guid Id,
    string Email,
    string? FirstName,
    string? LastName,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    IEnumerable<string> Roles
);
