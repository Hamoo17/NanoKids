using NanoKids.Core.Entities;

namespace NanoKids.Application.Classes.DTOs;

public record ClassDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public string AgeGroup { get; init; } = null!;
    public bool IsActive { get; init; }
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    public Guid? LevelId { get; init; }
    public string? LevelName { get; init; }
    public Guid? TeacherId { get; init; }
    public string? TeacherName { get; init; }
    public int StudentCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreateClassDto
{
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public AgeGroup AgeGroup { get; init; }
    public Guid BranchId { get; init; }
    public Guid? LevelId { get; init; }
    public Guid? TeacherId { get; init; }
    public bool IsActive { get; init; } = true;
}

public record UpdateClassDto
{
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public AgeGroup AgeGroup { get; init; }
    public Guid? LevelId { get; init; }
    public Guid? TeacherId { get; init; }
    public bool IsActive { get; init; }
}
