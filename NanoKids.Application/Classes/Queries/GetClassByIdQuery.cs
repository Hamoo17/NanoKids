using NanoKids.Application.Classes.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Classes.Queries;

/// <summary>
/// Query to retrieve a single class by ID.
/// </summary>
public record GetClassByIdQuery(Guid Id);

public class GetClassByIdQueryHandler
{
    private readonly IClassRepository _repository;

    public GetClassByIdQueryHandler(IClassRepository repository)
    {
        _repository = repository;
    }

    public async Task<ClassDto?> Handle(GetClassByIdQuery query, CancellationToken cancellationToken = default)
    {
        var classEntity = await _repository.GetByIdAsync(query.Id, cancellationToken);
        
        if (classEntity == null)
            return null;

        return new ClassDto
        {
            Id = classEntity.Id,
            Name = classEntity.Name,
            Description = classEntity.Description,
            Capacity = classEntity.Capacity,
            AgeGroup = classEntity.AgeGroup.ToString(),
            IsActive = classEntity.IsActive,
            BranchId = classEntity.BranchId,
            BranchName = classEntity.Branch.Name,
            LevelId = classEntity.LevelId,
            LevelName = classEntity.Level?.Name,
            TeacherId = classEntity.TeacherId,
            TeacherName = classEntity.Teacher != null ? $"{classEntity.Teacher.FirstName} {classEntity.Teacher.LastName}" : null,
            StudentCount = classEntity.Students.Count,
            CreatedAt = classEntity.CreatedAt,
            UpdatedAt = classEntity.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
