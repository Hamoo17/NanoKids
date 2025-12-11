using NanoKids.Application.Levels.DTOs;
using NanoKids.Core.Interfaces;
using NanoKids.Core.Resources;

namespace NanoKids.Application.Levels.Commands;

public record UpdateLevelCommand(Guid Id, UpdateLevelDto Dto);

public class UpdateLevelCommandHandler
{
    private readonly ILevelRepository _repository;

    public UpdateLevelCommandHandler(ILevelRepository repository)
    {
        _repository = repository;
    }

    public async Task<LevelDto?> Handle(
        UpdateLevelCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            return null;

        var nameExists = await _repository.NameExistsAsync(
            dto.Name, 
            entity.BranchId, 
            command.Id, 
            cancellationToken);
        
        if (nameExists)
        {
            var message = LocalizationService.GetMessage(MessageKeys.Level_NameExists, null, dto.Name);
            throw new InvalidOperationException(message);
        }

        entity.Name = dto.Name;
        entity.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(entity, cancellationToken);

        return new LevelDto
        {
            Id = updated.Id,
            Name = updated.Name,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            ClassCount = updated.Classes.Count(c => !c.IsDeleted),
            StudentCount = updated.Students.Count(s => !s.IsDeleted),
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
