namespace NanoKids.Application.Branches.DTOs;

public record BranchDto(
    Guid Id,
    string Name,
    string? Address,
    string? Phone,
    string? Email,
    bool IsActive,
    DateTime CreatedAt
);

public record CreateBranchDto(
    string Name,
    string? Address,
    string? Phone,
    string? Email,
    bool IsActive = true
);

public record UpdateBranchDto(
    string Name,
    string? Address,
    string? Phone,
    string? Email,
    bool IsActive
);
