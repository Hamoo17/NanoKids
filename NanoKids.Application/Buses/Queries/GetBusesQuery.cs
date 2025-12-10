using NanoKids.Application.Buses.DTOs;
using NanoKids.Application.Common.Models;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Buses.Queries;

/// <summary>
/// Query to retrieve paginated list of Buses with filters.
/// </summary>
public record GetBusesQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public Guid? DriverId { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Handler for GetBusesQuery.
/// </summary>
public class GetBusesQueryHandler
{
    private readonly IBusRepository _repository;

    public GetBusesQueryHandler(IBusRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<BusDto>> Handle(
        GetBusesQuery query, 
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.DriverId,
            query.SearchTerm,
            cancellationToken);

        var entities = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.DriverId,
            query.SearchTerm,
            cancellationToken);

        var items = entities.Select(e => new BusDto
        {
            Id = e.Id,
            BusName = e.BusName,
            DriverID = e.DriverID,
            DriverName = e.Driver?.DriverName,
            BranchId = e.BranchId,
            BranchName = e.Branch.Name,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<BusDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
