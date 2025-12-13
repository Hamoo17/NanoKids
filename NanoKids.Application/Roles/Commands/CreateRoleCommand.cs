using NanoKids.Application.Roles.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Roles.Commands;

/// <summary>
/// Command to create a new Role.
/// </summary>
public record CreateRoleCommand(CreateRoleDto Dto);

/// <summary>
/// Handler for CreateRoleCommand.
/// </summary>
public class CreateRoleCommandHandler
{
    private readonly IRoleRepository _repository;

    public CreateRoleCommandHandler(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<RoleDto> Handle(
        CreateRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Validate unique role name per branch
        var nameExists = await _repository.RoleNameExistsAsync(
            dto.RoleName,
            dto.BranchId,
            null,
            cancellationToken);

        if (nameExists)
            throw new InvalidOperationException($"A role with the name '{dto.RoleName}' already exists in this branch.");

        // Create entity
        var role = new Role
        {
            Id = Guid.NewGuid(),
            RoleName = dto.RoleName,
            BranchId = dto.BranchId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Save
        var created = await _repository.AddAsync(role, cancellationToken);

        // Map to DTO
        return new RoleDto
        {
            Id = created.Id,
            RoleName = created.RoleName,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            StaffCount = 0,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
