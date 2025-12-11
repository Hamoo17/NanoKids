
using NanoKids.Application.Common.Models;
using NanoKids.Application.Students.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Students.Queries;

/// <summary>
/// Query to retrieve paginated list of Students with filters.
/// </summary>
public record GetStudentsQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public Guid? ClassId { get; init; }
    public Guid? LevelId { get; init; }
    public Guid? ParentId { get; init; }
    public bool? IsActive { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Handler for GetStudentsQuery.
/// </summary>
public class GetStudentsQueryHandler
{
    private readonly IStudentRepository _repository;

    public GetStudentsQueryHandler(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<StudentDto>> Handle(
        GetStudentsQuery query,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.ClassId,
            query.LevelId,
            query.ParentId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        var entities = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.ClassId,
            query.LevelId,
            query.ParentId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        var items = entities.Select(s => new StudentDto
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            FullName = s.FullName,
            DateOfBirth = s.DateOfBirth,
            Gender = s.Gender.ToString(),
            IsActive = s.IsActive,
            EnrollmentDate = s.EnrollmentDate,
            WithdrawalDate = s.WithdrawalDate,
            Period = s.Period,
            Address = s.Address,
            BranchId = s.BranchId,
            BranchName = s.Branch.Name,
            ParentId = s.ParentId,
            ParentName = s.Parent?.FatherName,
            LevelId = s.LevelId,
            LevelName = s.Level?.Name,
            ClassId = s.ClassId,
            ClassName = s.Class?.Name,
            BusId = s.BusId,
            BusNumber = s.Bus?.BusName,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<StudentDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
