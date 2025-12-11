namespace NanoKids.Application.Students.DTOs;

/// <summary>
/// DTO for returning Student data to API clients.
/// </summary>
public record StudentDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public string FullName { get; init; } = null!;
    public DateOnly DateOfBirth { get; init; }
    public string Gender { get; init; } = null!;
    public bool IsActive { get; init; }
    public DateTime? EnrollmentDate { get; init; }
    public DateTime? WithdrawalDate { get; init; }
    public string? Period { get; init; }
    public string? Address { get; init; }
    
    // Branch information
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    
    // Parent information
    public Guid? ParentId { get; init; }
    public string? ParentName { get; init; }
    
    // Level information
    public Guid? LevelId { get; init; }
    public string? LevelName { get; init; }
    
    // Class information
    public Guid? ClassId { get; init; }
    public string? ClassName { get; init; }
    
    // Bus information
    public Guid? BusId { get; init; }
    public string? BusNumber { get; init; }
    
    // Audit information
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>
/// DTO for creating a new Student.
/// </summary>
public record CreateStudentDto
{
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public DateOnly DateOfBirth { get; init; }
    public string Gender { get; init; } = null!;
    public bool IsActive { get; init; } = true;
    public DateTime? EnrollmentDate { get; init; }
    public string? Period { get; init; }
    public string? Address { get; init; }
    public Guid BranchId { get; init; }
    public Guid? ParentId { get; init; }
    public Guid? LevelId { get; init; }
    public Guid? ClassId { get; init; }
    public Guid? BusId { get; init; }
}

/// <summary>
/// DTO for updating an existing Student.
/// </summary>
public record UpdateStudentDto
{
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public DateOnly DateOfBirth { get; init; }
    public string Gender { get; init; } = null!;
    public bool IsActive { get; init; }
    public DateTime? EnrollmentDate { get; init; }
    public DateTime? WithdrawalDate { get; init; }
    public string? Period { get; init; }
    public string? Address { get; init; }
    public Guid? ParentId { get; init; }
    public Guid? LevelId { get; init; }
    public Guid? ClassId { get; init; }
    public Guid? BusId { get; init; }
}
