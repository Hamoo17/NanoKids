namespace NanoKids.Application.Buses.DTOs;

/// <summary>
/// DTO for returning Bus data to API clients.
/// </summary>
public record BusDto
{
    public Guid Id { get; init; }
    public string BusName { get; init; } = null!;
    
    // Driver information
    public Guid? DriverID { get; init; }
    public string? DriverName { get; init; }
    
    // Branch information
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    
    // Audit information
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new Bus.
/// </summary>
public record CreateBusDto
{
    public string BusName { get; init; } = null!;
    public Guid BranchId { get; init; }
    public Guid? DriverID { get; init; }
}

/// <summary>
/// DTO for updating an existing Bus.
/// </summary>
public record UpdateBusDto
{
    public string BusName { get; init; } = null!;
    public Guid? DriverID { get; init; }
}
