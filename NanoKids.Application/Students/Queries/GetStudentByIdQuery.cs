using NanoKids.Application.Students.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Students.Queries;

/// <summary>
/// Query to retrieve a single Student by ID.
/// </summary>
public record GetStudentByIdQuery(Guid Id);

/// <summary>
/// Handler for GetStudentByIdQuery.
/// </summary>
public class GetStudentByIdQueryHandler
{
    private readonly IStudentRepository _repository;

    public GetStudentByIdQueryHandler(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentDto?> Handle(
        GetStudentByIdQuery query, 
        CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (entity == null)
            return null;

        return new StudentDto
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            FullName = entity.FullName,
            DateOfBirth = entity.DateOfBirth,
            Gender = entity.Gender.ToString(),
            IsActive = entity.IsActive,
            EnrollmentDate = entity.EnrollmentDate,
            WithdrawalDate = entity.WithdrawalDate,
            Period = entity.Period,
            Address = entity.Address,
            BranchId = entity.BranchId,
            BranchName = entity.Branch.Name,
            ParentId = entity.ParentId,
            ParentName = entity.Parent?.FatherName,
            LevelId = entity.LevelId,
            LevelName = entity.Level?.Name,
            ClassId = entity.ClassId,
            ClassName = entity.Class?.Name,
            BusId = entity.BusId,
            BusNumber = entity.Bus?.BusName,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
