namespace NanoKids.Application.Staff.DTOs;

/// <summary>
/// DTO for returning Staff data to API clients.
/// </summary>
public record StaffDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public string FullName { get; init; } = null!;
    public string? Phone { get; init; }
    public DateTime? HireDate { get; init; }
    public decimal BaseSalary { get; init; }
    public string? DeviceUserID { get; init; }
    public bool IsActive { get; init; }
    public TimeSpan? WorkStartTime { get; init; }
    public TimeSpan? WorkEndTime { get; init; }
    public int GracePeriod { get; init; }
    public bool Show_salary { get; init; }
    public bool Show_attend { get; init; }
    public bool Show_Leave { get; init; }
    public int Work_days { get; init; }
    public Guid? RoleID { get; init; }
    public string? RoleName { get; init; }
    public Guid? UserId { get; init; }
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    public int ClassCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new Staff member.
/// </summary>
public record CreateStaffDto
{
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public string? Phone { get; init; }
    public DateTime? HireDate { get; init; }
    public decimal BaseSalary { get; init; }
    public string? DeviceUserID { get; init; }
    public bool IsActive { get; init; } = true;
    public TimeSpan? WorkStartTime { get; init; }
    public TimeSpan? WorkEndTime { get; init; }
    public int GracePeriod { get; init; }
    public bool Show_salary { get; init; }
    public bool Show_attend { get; init; }
    public bool Show_Leave { get; init; }
    public int Work_days { get; init; }
    public Guid? RoleID { get; init; }
    public Guid? UserId { get; init; }
    public Guid BranchId { get; init; }
}

/// <summary>
/// DTO for updating an existing Staff member.
/// </summary>
public record UpdateStaffDto
{
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public string? Phone { get; init; }
    public DateTime? HireDate { get; init; }
    public decimal BaseSalary { get; init; }
    public string? DeviceUserID { get; init; }
    public bool IsActive { get; init; }
    public TimeSpan? WorkStartTime { get; init; }
    public TimeSpan? WorkEndTime { get; init; }
    public int GracePeriod { get; init; }
    public bool Show_salary { get; init; }
    public bool Show_attend { get; init; }
    public bool Show_Leave { get; init; }
    public int Work_days { get; init; }
    public Guid? RoleID { get; init; }
    public Guid? UserId { get; init; }
}
