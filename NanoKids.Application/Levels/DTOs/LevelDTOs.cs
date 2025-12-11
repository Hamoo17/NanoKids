namespace NanoKids.Application.Levels.DTOs;

/// <summary>
/// DTO for returning Level data to API clients.
/// </summary>
public record LevelDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    
    // Branch information
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    
    // Computed properties
    public int ClassCount { get; init; }
    public int StudentCount { get; init; }
    
    // Audit information
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new Level.
/// </summary>
public record CreateLevelDto
{
    public string Name { get; init; } = null!;
    public Guid BranchId { get; init; }
}

/// <summary>
/// DTO for updating an existing Level.
/// </summary>
public record UpdateLevelDto
{
    public string Name { get; init; } = null!;
}
