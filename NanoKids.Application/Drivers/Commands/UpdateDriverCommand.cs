using NanoKids.Application.Drivers.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Drivers.Commands;

/// <summary>
/// Command to update an existing Driver.
/// </summary>
public record UpdateDriverCommand(Guid Id, UpdateDriverDto Dto);

/// <summary>
/// Handler for UpdateDriverCommand.
/// </summary>
public class UpdateDriverCommandHandler
{
    private readonly IDriverRepository _repository;

    public UpdateDriverCommandHandler(IDriverRepository repository)
    {
        _repository = repository;
    }

    public async Task<DriverDto?> Handle(
        UpdateDriverCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            return null;

        // Business rule validation: Check if new ID number is unique (if provided)
        if (!string.IsNullOrWhiteSpace(dto.IDNumber))
        {
            var idExists = await _repository.IDNumberExistsAsync(
                dto.IDNumber, 
                entity.BranchId, 
                command.Id, 
                cancellationToken);
            
            if (idExists)
                throw new InvalidOperationException($"A driver with ID number '{dto.IDNumber}' already exists in this branch.");
        }

        entity.DriverName = dto.DriverName;
        entity.Phone = dto.Phone;
        entity.Address = dto.Address;
        entity.IDNumber = dto.IDNumber;
        entity.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(entity, cancellationToken);

        return new DriverDto
        {
            Id = updated.Id,
            DriverName = updated.DriverName,
            Phone = updated.Phone,
            Address = updated.Address,
            IDNumber = updated.IDNumber,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            AssignedBusesCount = updated.Buses.Count(b => !b.IsDeleted),
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
