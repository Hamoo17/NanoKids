using NanoKids.Application.Levels.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Levels.Queries;

public record GetLevelByIdQuery(Guid Id);

public class GetLevelByIdQueryHandler
{
    private readonly ILevelRepository _repository;

    public GetLevelByIdQueryHandler(ILevelRepository repository)
    {
        _repository = repository;
    }

    public async Task<LevelDto?> Handle(
        GetLevelByIdQuery query, 
        CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (entity == null)
            return null;

        return new LevelDto
        {
            Id = entity.Id,
            Name = entity.Name,
            BranchId = entity.BranchId,
            BranchName = entity.Branch.Name,
            ClassCount = entity.Classes.Count(c => !c.IsDeleted),
            StudentCount = entity.Students.Count(s => !s.IsDeleted),
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
