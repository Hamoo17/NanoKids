using NanoKids.Application.Parents.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Core.Resources;

namespace NanoKids.Application.Parents.Commands;

/// <summary>
/// Command to create a new Parent.
/// </summary>
public record CreateParentCommand(CreateParentDto Dto);

/// <summary>
/// Handler for CreateParentCommand.
/// </summary>
public class CreateParentCommandHandler
{
    private readonly IParentRepository _repository;

    public CreateParentCommandHandler(IParentRepository repository)
    {
        _repository = repository;
    }

    public async Task<ParentDto> Handle(
        CreateParentCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Business rule validation: Check if email is unique (if provided)
        if (!string.IsNullOrWhiteSpace(dto.FatherEmail))
        {
            var emailExists = await _repository.EmailExistsAsync(
                dto.FatherEmail, 
                dto.BranchId, 
                null, 
                cancellationToken);
            
            if (emailExists)
                throw new InvalidOperationException(
                    LocalizationService.GetMessage(MessageKeys.ParentEmailExists, null, dto.FatherEmail));
        }

        // Create entity
        var entity = new Parent
        {
            Id = Guid.NewGuid(),
            FatherName = dto.FatherName,
            FatherPhone = dto.FatherPhone,
            FatherEmail = dto.FatherEmail,
            MotherName = dto.MotherName,
            MotherPhone = dto.MotherPhone,
            Address = dto.Address,
            ParentStatus = ParentStatus.Active,
            BranchId = dto.BranchId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity, cancellationToken);

        return new ParentDto
        {
            Id = created.Id,
            FatherName = created.FatherName,
            FatherPhone = created.FatherPhone,
            FatherEmail = created.FatherEmail,
            MotherName = created.MotherName,
            MotherPhone = created.MotherPhone,
            Address = created.Address,
            ParentStatus = created.ParentStatus.ToString(),
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            StudentCount = 0,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
