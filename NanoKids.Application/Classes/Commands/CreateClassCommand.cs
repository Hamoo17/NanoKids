using NanoKids.Application.Classes.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Classes.Commands;

/// <summary>
/// Command to create a new class.
/// </summary>
public record CreateClassCommand(CreateClassDto Dto);

public class CreateClassCommandHandler
{
    private readonly IClassRepository _repository;

    public CreateClassCommandHandler(IClassRepository repository)
    {
        _repository = repository;
    }

    public async Task<ClassDto> Handle(CreateClassCommand command, CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Validate branch exists
        var branchExists = await _repository.BranchExistsAsync(dto.BranchId, cancellationToken);
        if (!branchExists)
            throw new InvalidOperationException("Branch not found");

        // Validate level exists if provided
        if (dto.LevelId.HasValue)
        {
            var levelExists = await _repository.LevelExistsAsync(dto.LevelId.Value, dto.BranchId, cancellationToken);
            if (!levelExists)
                throw new InvalidOperationException("Level not found in the specified branch");
        }

        // Validate teacher exists if provided
        if (dto.TeacherId.HasValue)
        {
            var teacherExists = await _repository.TeacherExistsAsync(dto.TeacherId.Value, dto.BranchId, cancellationToken);
            if (!teacherExists)
                throw new InvalidOperationException("Teacher not found in the specified branch");
        }

        var classEntity = new Class
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Capacity = dto.Capacity,
            AgeGroup = dto.AgeGroup,
            BranchId = dto.BranchId,
            LevelId = dto.LevelId,
            TeacherId = dto.TeacherId,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(classEntity, cancellationToken);

        return new ClassDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            Capacity = created.Capacity,
            AgeGroup = created.AgeGroup.ToString(),
            IsActive = created.IsActive,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            LevelId = created.LevelId,
            LevelName = created.Level?.Name,
            TeacherId = created.TeacherId,
            TeacherName = created.Teacher != null ? $"{created.Teacher.FirstName} {created.Teacher.LastName}" : null,
            StudentCount = created.Students.Count,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
