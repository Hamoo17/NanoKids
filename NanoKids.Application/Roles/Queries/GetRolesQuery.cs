using NanoKids.Application.Common.Models;
using NanoKids.Application.Roles.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Roles.Queries;

/// <summary>
/// Query to retrieve paginated list of Roles with filters.
/// </summary>
public record GetRolesQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Handler for GetRolesQuery.
/// </summary>
public class GetRolesQueryHandler
{
    private readonly IRoleRepository _repository;

    public GetRolesQueryHandler(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<RoleDto>> Handle(
        GetRolesQuery query,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.SearchTerm,
            cancellationToken);

        var roles = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.SearchTerm,
            cancellationToken);

        var items = roles.Select(r => new RoleDto
        {
            Id = r.Id,
            RoleName = r.RoleName,
            BranchId = r.BranchId,
            BranchName = r.Branch.Name,
            StaffCount = r.StaffMembers.Count(s => !s.IsDeleted),
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<RoleDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
