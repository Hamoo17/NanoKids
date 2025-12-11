using NanoKids.Application.Classes.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Classes.Commands;

/// <summary>
/// Command to update an existing class.
/// </summary>
public record UpdateClassCommand(Guid Id, UpdateClassDto Dto);

public class UpdateClassCommandHandler
{
    private readonly IClassRepository _repository;

    public UpdateClassCommandHandler(IClassRepository repository)
    {
        _repository = repository;
    }

    public async Task<ClassDto?> Handle(UpdateClassCommand command, CancellationToken cancellationToken = default)
    {
        var classEntity = await _repository.GetByIdAsync(command.Id, cancellationToken);

        if (classEntity == null)
            return null;

        var dto = command.Dto;

        // Validate level exists if provided
        if (dto.LevelId.HasValue)
        {
            var levelExists = await _repository.LevelExistsAsync(dto.LevelId.Value, classEntity.BranchId, cancellationToken);
            if (!levelExists)
                throw new InvalidOperationException("Level not found in the class's branch");
        }

        // Validate teacher exists if provided
        if (dto.TeacherId.HasValue)
        {
            var teacherExists = await _repository.TeacherExistsAsync(dto.TeacherId.Value, classEntity.BranchId, cancellationToken);
            if (!teacherExists)
                throw new InvalidOperationException("Teacher not found in the class's branch");
        }

        classEntity.Name = dto.Name;
        classEntity.Description = dto.Description;
        classEntity.Capacity = dto.Capacity;
        classEntity.AgeGroup = dto.AgeGroup;
        classEntity.LevelId = dto.LevelId;
        classEntity.TeacherId = dto.TeacherId;
        classEntity.IsActive = dto.IsActive;
        classEntity.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(classEntity, cancellationToken);

        return new ClassDto
        {
            Id = updated.Id,
            Name = updated.Name,
            Description = updated.Description,
            Capacity = updated.Capacity,
            AgeGroup = updated.AgeGroup.ToString(),
            IsActive = updated.IsActive,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            LevelId = updated.LevelId,
            LevelName = updated.Level?.Name,
            TeacherId = updated.TeacherId,
            TeacherName = updated.Teacher != null ? $"{updated.Teacher.FirstName} {updated.Teacher.LastName}" : null,
            StudentCount = updated.Students.Count,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
