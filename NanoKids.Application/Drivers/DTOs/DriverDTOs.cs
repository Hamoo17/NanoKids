namespace NanoKids.Application.Drivers.DTOs;

/// <summary>
/// DTO for returning Driver data to API clients.
/// </summary>
public record DriverDto
{
    public Guid Id { get; init; }
    public string DriverName { get; init; } = null!;
    public string? Phone { get; init; }
    public string? Address { get; init; }
    public string? IDNumber { get; init; }
    
    // Branch information
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    
    // Computed properties
    public int AssignedBusesCount { get; init; }
    
    // Audit information
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new Driver.
/// </summary>
public record CreateDriverDto
{
    public string DriverName { get; init; } = null!;
    public string? Phone { get; init; }
    public string? Address { get; init; }
    public string? IDNumber { get; init; }
    public Guid BranchId { get; init; }
}

/// <summary>
/// DTO for updating an existing Driver.
/// </summary>
public record UpdateDriverDto
{
    public string DriverName { get; init; } = null!;
    public string? Phone { get; init; }
    public string? Address { get; init; }
    public string? IDNumber { get; init; }
}
