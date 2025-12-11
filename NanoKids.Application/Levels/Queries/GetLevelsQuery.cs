using NanoKids.Application.Common.Models;
using NanoKids.Application.Levels.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Levels.Queries;

public record GetLevelsQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public string? SearchTerm { get; init; }
}

public class GetLevelsQueryHandler
{
    private readonly ILevelRepository _repository;

    public GetLevelsQueryHandler(ILevelRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<LevelDto>> Handle(
        GetLevelsQuery query, 
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.SearchTerm,
            cancellationToken);

        var entities = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.SearchTerm,
            cancellationToken);

        var items = entities.Select(e => new LevelDto
        {
            Id = e.Id,
            Name = e.Name,
            BranchId = e.BranchId,
            BranchName = e.Branch.Name,
            ClassCount = e.Classes.Count(c => !c.IsDeleted),
            StudentCount = e.Students.Count(s => !s.IsDeleted),
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<LevelDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
