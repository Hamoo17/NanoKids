using NanoKids.Application.Roles.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Roles.Commands;

/// <summary>
/// Command to update an existing Role.
/// </summary>
public record UpdateRoleCommand(Guid Id, UpdateRoleDto Dto);

/// <summary>
/// Handler for UpdateRoleCommand.
/// </summary>
public class UpdateRoleCommandHandler
{
    private readonly IRoleRepository _repository;

    public UpdateRoleCommandHandler(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<RoleDto?> Handle(
        UpdateRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Get existing role
        var role = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (role == null)
            return null;

        // Validate unique role name per branch (excluding current role)
        var nameExists = await _repository.RoleNameExistsAsync(
            dto.RoleName,
            role.BranchId,
            command.Id,
            cancellationToken);

        if (nameExists)
            throw new InvalidOperationException($"A role with the name '{dto.RoleName}' already exists in this branch.");

        // Update entity
        role.RoleName = dto.RoleName;
        role.UpdatedAt = DateTime.UtcNow;

        // Save
        var updated = await _repository.UpdateAsync(role, cancellationToken);

        // Map to DTO
        return new RoleDto
        {
            Id = updated.Id,
            RoleName = updated.RoleName,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            StaffCount = updated.StaffMembers.Count(s => !s.IsDeleted),
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
