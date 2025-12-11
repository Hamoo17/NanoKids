using NanoKids.Application.Classes.DTOs;
using NanoKids.Application.Common.Models;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Classes.Queries;

/// <summary>
/// Query to retrieve paginated list of classes.
/// </summary>
public record GetClassesQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public Guid? TeacherId { get; init; }
    public bool? IsActive { get; init; }
    public string? SearchTerm { get; init; }
}

public class GetClassesQueryHandler
{
    private readonly IClassRepository _repository;

    public GetClassesQueryHandler(IClassRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<ClassDto>> Handle(GetClassesQuery query, CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.TeacherId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        var classes = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.TeacherId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        var items = classes.Select(c => new ClassDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            Capacity = c.Capacity,
            AgeGroup = c.AgeGroup.ToString(),
            IsActive = c.IsActive,
            BranchId = c.BranchId,
            BranchName = c.Branch.Name,
            LevelId = c.LevelId,
            LevelName = c.Level?.Name,
            TeacherId = c.TeacherId,
            TeacherName = c.Teacher != null ? $"{c.Teacher.FirstName} {c.Teacher.LastName}" : null,
            StudentCount = c.Students.Count,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<ClassDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
