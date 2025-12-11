namespace NanoKids.Application.Parents.DTOs;

/// <summary>
/// DTO for returning Parent data to API clients.
/// </summary>
public record ParentDto
{
    public Guid Id { get; init; }
    public string FatherName { get; init; } = null!;
    public string? FatherPhone { get; init; }
    public string? FatherEmail { get; init; }
    public string? MotherName { get; init; }
    public string? MotherPhone { get; init; }
    public string? Address { get; init; }
    public string ParentStatus { get; init; } = null!;
    
    // Branch information
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    
    // Computed properties
    public int StudentCount { get; init; }
    
    // Audit information
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new Parent.
/// </summary>
public record CreateParentDto
{
    public string FatherName { get; init; } = null!;
    public string? FatherPhone { get; init; }
    public string? FatherEmail { get; init; }
    public string? MotherName { get; init; }
    public string? MotherPhone { get; init; }
    public string? Address { get; init; }
    public Guid BranchId { get; init; }
}

/// <summary>
/// DTO for updating an existing Parent.
/// </summary>
public record UpdateParentDto
{
    public string FatherName { get; init; } = null!;
    public string? FatherPhone { get; init; }
    public string? FatherEmail { get; init; }
    public string? MotherName { get; init; }
    public string? MotherPhone { get; init; }
    public string? Address { get; init; }
    public string ParentStatus { get; init; } = null!;
}
