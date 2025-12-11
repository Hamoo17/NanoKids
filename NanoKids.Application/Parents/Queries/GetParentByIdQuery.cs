using NanoKids.Application.Parents.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Parents.Queries;

/// <summary>
/// Query to retrieve a single Parent by ID.
/// </summary>
public record GetParentByIdQuery(Guid Id);

/// <summary>
/// Handler for GetParentByIdQuery.
/// </summary>
public class GetParentByIdQueryHandler
{
    private readonly IParentRepository _repository;

    public GetParentByIdQueryHandler(IParentRepository repository)
    {
        _repository = repository;
    }

    public async Task<ParentDto?> Handle(
        GetParentByIdQuery query, 
        CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (entity == null)
            return null;

        return new ParentDto
        {
            Id = entity.Id,
            FatherName = entity.FatherName,
            FatherPhone = entity.FatherPhone,
            FatherEmail = entity.FatherEmail,
            MotherName = entity.MotherName,
            MotherPhone = entity.MotherPhone,
            Address = entity.Address,
            ParentStatus = entity.ParentStatus.ToString(),
            BranchId = entity.BranchId,
            BranchName = entity.Branch.Name,
            StudentCount = entity.Students.Count(s => !s.IsDeleted),
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
