
using NanoKids.Application.Common.Models;
using NanoKids.Application.Parents.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Parents.Queries;

/// <summary>
/// Query to retrieve paginated list of Parents with filters.
/// </summary>
public record GetParentsQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public string? ParentStatus { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Handler for GetParentsQuery.
/// </summary>
public class GetParentsQueryHandler
{
    private readonly IParentRepository _repository;

    public GetParentsQueryHandler(IParentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<ParentDto>> Handle(
        GetParentsQuery query,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.ParentStatus,
            query.SearchTerm,
            cancellationToken);

        var entities = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.ParentStatus,
            query.SearchTerm,
            cancellationToken);

        var items = entities.Select(p => new ParentDto
        {
            Id = p.Id,
            FatherName = p.FatherName,
            FatherPhone = p.FatherPhone,
            FatherEmail = p.FatherEmail,
            MotherName = p.MotherName,
            MotherPhone = p.MotherPhone,
            Address = p.Address,
            ParentStatus = p.ParentStatus.ToString(),
            BranchId = p.BranchId,
            BranchName = p.Branch.Name,
            StudentCount = p.Students.Count(s => !s.IsDeleted),
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<ParentDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
