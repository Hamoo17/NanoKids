using NanoKids.Application.Levels.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Core.Resources;

namespace NanoKids.Application.Levels.Commands;

public record CreateLevelCommand(CreateLevelDto Dto);

public class CreateLevelCommandHandler
{
    private readonly ILevelRepository _repository;

    public CreateLevelCommandHandler(ILevelRepository repository)
    {
        _repository = repository;
    }

    public async Task<LevelDto> Handle(
        CreateLevelCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var nameExists = await _repository.NameExistsAsync(
            dto.Name, 
            dto.BranchId, 
            null, 
            cancellationToken);
        
        if (nameExists)
        {
            var message = LocalizationService.GetMessage(MessageKeys.Level_NameExists, null, dto.Name);
            throw new InvalidOperationException(message);
        }

        var entity = new Level
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            BranchId = dto.BranchId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity, cancellationToken);

        return new LevelDto
        {
            Id = created.Id,
            Name = created.Name,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            ClassCount = 0,
            StudentCount = 0,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
