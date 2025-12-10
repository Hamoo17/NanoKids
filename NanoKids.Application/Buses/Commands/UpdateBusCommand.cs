using NanoKids.Application.Buses.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Buses.Commands;

/// <summary>
/// Command to update an existing Bus.
/// </summary>
public record UpdateBusCommand(Guid Id, UpdateBusDto Dto);

/// <summary>
/// Handler for UpdateBusCommand.
/// </summary>
public class UpdateBusCommandHandler
{
    private readonly IBusRepository _repository;

    public UpdateBusCommandHandler(IBusRepository repository)
    {
        _repository = repository;
    }

    public async Task<BusDto?> Handle(
        UpdateBusCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            return null;

        // Business rule validation: Check if new name is unique
        var nameExists = await _repository.NameExistsAsync(
            dto.BusName, 
            entity.BranchId, 
            command.Id, 
            cancellationToken);
        
        if (nameExists)
            throw new InvalidOperationException($"A bus with the name '{dto.BusName}' already exists in this branch.");

        entity.BusName = dto.BusName;
        entity.DriverID = dto.DriverID;
        entity.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(entity, cancellationToken);

        return new BusDto
        {
            Id = updated.Id,
            BusName = updated.BusName,
            DriverID = updated.DriverID,
            DriverName = updated.Driver?.DriverName,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
