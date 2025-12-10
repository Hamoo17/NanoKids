using NanoKids.Application.Drivers.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Drivers.Queries;

/// <summary>
/// Query to retrieve a single Driver by ID.
/// </summary>
public record GetDriverByIdQuery(Guid Id);

/// <summary>
/// Handler for GetDriverByIdQuery.
/// </summary>
public class GetDriverByIdQueryHandler
{
    private readonly IDriverRepository _repository;

    public GetDriverByIdQueryHandler(IDriverRepository repository)
    {
        _repository = repository;
    }

    public async Task<DriverDto?> Handle(
        GetDriverByIdQuery query, 
        CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (entity == null)
            return null;

        return new DriverDto
        {
            Id = entity.Id,
            DriverName = entity.DriverName,
            Phone = entity.Phone,
            Address = entity.Address,
            IDNumber = entity.IDNumber,
            BranchId = entity.BranchId,
            BranchName = entity.Branch.Name,
            AssignedBusesCount = entity.Buses.Count(b => !b.IsDeleted),
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
