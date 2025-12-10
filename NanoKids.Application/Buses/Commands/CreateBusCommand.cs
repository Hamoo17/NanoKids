using NanoKids.Application.Buses.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Buses.Commands;

/// <summary>
/// Command to create a new Bus.
/// </summary>
public record CreateBusCommand(CreateBusDto Dto);

/// <summary>
/// Handler for CreateBusCommand.
/// </summary>
public class CreateBusCommandHandler
{
    private readonly IBusRepository _repository;

    public CreateBusCommandHandler(IBusRepository repository)
    {
        _repository = repository;
    }

    public async Task<BusDto> Handle(
        CreateBusCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Business rule validation: Check if name is unique
        var nameExists = await _repository.NameExistsAsync(
            dto.BusName, 
            dto.BranchId, 
            null, 
            cancellationToken);
        
        if (nameExists)
            throw new InvalidOperationException($"A bus with the name '{dto.BusName}' already exists in this branch.");

        // Create entity
        var entity = new Bus
        {
            Id = Guid.NewGuid(),
            BusName = dto.BusName,
            BranchId = dto.BranchId,
            DriverID = dto.DriverID,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity, cancellationToken);

        return new BusDto
        {
            Id = created.Id,
            BusName = created.BusName,
            DriverID = created.DriverID,
            DriverName = created.Driver?.DriverName,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
