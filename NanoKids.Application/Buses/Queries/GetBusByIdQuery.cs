using NanoKids.Application.Buses.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Buses.Queries;

/// <summary>
/// Query to retrieve a single Bus by ID.
/// </summary>
public record GetBusByIdQuery(Guid Id);

/// <summary>
/// Handler for GetBusByIdQuery.
/// </summary>
public class GetBusByIdQueryHandler
{
    private readonly IBusRepository _repository;

    public GetBusByIdQueryHandler(IBusRepository repository)
    {
        _repository = repository;
    }

    public async Task<BusDto?> Handle(
        GetBusByIdQuery query, 
        CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (entity == null)
            return null;

        return new BusDto
        {
            Id = entity.Id,
            BusName = entity.BusName,
            DriverID = entity.DriverID,
            DriverName = entity.Driver?.DriverName,
            BranchId = entity.BranchId,
            BranchName = entity.Branch.Name,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
