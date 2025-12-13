using NanoKids.Application.Roles.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Roles.Queries;

/// <summary>
/// Query to retrieve a single Role by ID.
/// </summary>
public record GetRoleByIdQuery(Guid Id);

/// <summary>
/// Handler for GetRoleByIdQuery.
/// </summary>
public class GetRoleByIdQueryHandler
{
    private readonly IRoleRepository _repository;

    public GetRoleByIdQueryHandler(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<RoleDto?> Handle(
        GetRoleByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var role = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (role == null)
            return null;

        return new RoleDto
        {
            Id = role.Id,
            RoleName = role.RoleName,
            BranchId = role.BranchId,
            BranchName = role.Branch.Name,
            StaffCount = role.StaffMembers.Count(s => !s.IsDeleted),
            CreatedAt = role.CreatedAt,
            UpdatedAt = role.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
