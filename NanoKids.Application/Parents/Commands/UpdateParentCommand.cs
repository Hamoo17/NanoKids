using NanoKids.Application.Parents.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Core.Resources;

namespace NanoKids.Application.Parents.Commands;

/// <summary>
/// Command to update an existing Parent.
/// </summary>
public record UpdateParentCommand(Guid Id, UpdateParentDto Dto);

/// <summary>
/// Handler for UpdateParentCommand.
/// </summary>
public class UpdateParentCommandHandler
{
    private readonly IParentRepository _repository;

    public UpdateParentCommandHandler(IParentRepository repository)
    {
        _repository = repository;
    }

    public async Task<ParentDto?> Handle(
        UpdateParentCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            return null;

        // Business rule validation: Check if new email is unique (if changed)
        if (!string.IsNullOrWhiteSpace(dto.FatherEmail) && dto.FatherEmail != entity.FatherEmail)
        {
            var emailExists = await _repository.EmailExistsAsync(
                dto.FatherEmail, 
                entity.BranchId, 
                command.Id, 
                cancellationToken);
            
            if (emailExists)
                throw new InvalidOperationException(
                    LocalizationService.GetMessage(MessageKeys.ParentEmailExists, null, dto.FatherEmail));
        }

        // Parse status
        if (!Enum.TryParse<ParentStatus>(dto.ParentStatus, out var status))
            throw new InvalidOperationException("Invalid parent status");

        // Update entity properties
        entity.FatherName = dto.FatherName;
        entity.FatherPhone = dto.FatherPhone;
        entity.FatherEmail = dto.FatherEmail;
        entity.MotherName = dto.MotherName;
        entity.MotherPhone = dto.MotherPhone;
        entity.Address = dto.Address;
        entity.ParentStatus = status;
        entity.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(entity, cancellationToken);

        return new ParentDto
        {
            Id = updated.Id,
            FatherName = updated.FatherName,
            FatherPhone = updated.FatherPhone,
            FatherEmail = updated.FatherEmail,
            MotherName = updated.MotherName,
            MotherPhone = updated.MotherPhone,
            Address = updated.Address,
            ParentStatus = updated.ParentStatus.ToString(),
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            StudentCount = updated.Students.Count(s => !s.IsDeleted),
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
