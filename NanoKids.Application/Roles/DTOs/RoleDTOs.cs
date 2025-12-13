namespace NanoKids.Application.Roles.DTOs;

/// <summary>
/// DTO for returning Role data to API clients.
/// </summary>
public record RoleDto
{
    public Guid Id { get; init; }
    public string RoleName { get; init; } = null!;
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    public int StaffCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new Role.
/// </summary>
public record CreateRoleDto
{
    public string RoleName { get; init; } = null!;
    public Guid BranchId { get; init; }
}

/// <summary>
/// DTO for updating an existing Role.
/// </summary>
public record UpdateRoleDto
{
    public string RoleName { get; init; } = null!;
}
