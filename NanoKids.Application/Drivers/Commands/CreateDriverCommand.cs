using NanoKids.Application.Drivers.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Drivers.Commands;

/// <summary>
/// Command to create a new Driver.
/// </summary>
public record CreateDriverCommand(CreateDriverDto Dto);

/// <summary>
/// Handler for CreateDriverCommand.
/// </summary>
public class CreateDriverCommandHandler
{
    private readonly IDriverRepository _repository;

    public CreateDriverCommandHandler(IDriverRepository repository)
    {
        _repository = repository;
    }

    public async Task<DriverDto> Handle(
        CreateDriverCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Business rule validation: Check if ID number is unique (if provided)
        if (!string.IsNullOrWhiteSpace(dto.IDNumber))
        {
            var idExists = await _repository.IDNumberExistsAsync(
                dto.IDNumber, 
                dto.BranchId, 
                null, 
                cancellationToken);
            
            if (idExists)
                throw new InvalidOperationException($"A driver with ID number '{dto.IDNumber}' already exists in this branch.");
        }

        // Create entity
        var entity = new Driver
        {
            Id = Guid.NewGuid(),
            DriverName = dto.DriverName,
            Phone = dto.Phone,
            Address = dto.Address,
            IDNumber = dto.IDNumber,
            BranchId = dto.BranchId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity, cancellationToken);

        return new DriverDto
        {
            Id = created.Id,
            DriverName = created.DriverName,
            Phone = created.Phone,
            Address = created.Address,
            IDNumber = created.IDNumber,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            AssignedBusesCount = 0,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
