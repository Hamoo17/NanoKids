using NanoKids.Application.Common.Models;
using NanoKids.Application.Drivers.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Drivers.Queries;

/// <summary>
/// Query to retrieve paginated list of Drivers with filters.
/// </summary>
public record GetDriversQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Handler for GetDriversQuery.
/// </summary>
public class GetDriversQueryHandler
{
    private readonly IDriverRepository _repository;

    public GetDriversQueryHandler(IDriverRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<DriverDto>> Handle(
        GetDriversQuery query, 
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

        var items = entities.Select(e => new DriverDto
        {
            Id = e.Id,
            DriverName = e.DriverName,
            Phone = e.Phone,
            Address = e.Address,
            IDNumber = e.IDNumber,
            BranchId = e.BranchId,
            BranchName = e.Branch.Name,
            AssignedBusesCount = e.Buses.Count(b => !b.IsDeleted),
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<DriverDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
