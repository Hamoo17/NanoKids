using NanoKids.Application.Students.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Core.Resources;

namespace NanoKids.Application.Students.Commands;

/// <summary>
/// Command to create a new Student.
/// </summary>
public record CreateStudentCommand(CreateStudentDto Dto);

/// <summary>
/// Handler for CreateStudentCommand.
/// </summary>
public class CreateStudentCommandHandler
{
    private readonly IStudentRepository _repository;

    public CreateStudentCommandHandler(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentDto> Handle(
        CreateStudentCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Business rule validation: Check if parent exists (if provided)
        if (dto.ParentId.HasValue)
        {
            var parentExists = await _repository.ParentExistsAsync(
                dto.ParentId.Value,
                dto.BranchId,
                cancellationToken);

            if (!parentExists)
                throw new InvalidOperationException(
                    LocalizationService.GetMessage(MessageKeys.Parent_NotFound));
        }

        // Business rule validation: Check if level exists (if provided)
        if (dto.LevelId.HasValue)
        {
            var levelExists = await _repository.LevelExistsAsync(
                dto.LevelId.Value,
                dto.BranchId,
                cancellationToken);

            if (!levelExists)
                throw new InvalidOperationException(
                    LocalizationService.GetMessage(MessageKeys.LevelNotFound));
        }

        // Business rule validation: Check if class exists (if provided)
        if (dto.ClassId.HasValue)
        {
            var classExists = await _repository.ClassExistsAsync(
                dto.ClassId.Value,
                dto.BranchId,
                cancellationToken);

            if (!classExists)
                throw new InvalidOperationException(
                    LocalizationService.GetMessage(MessageKeys.ClassNotFound));
        }

        // Business rule validation: Check if bus exists (if provided)
        if (dto.BusId.HasValue)
        {
            var busExists = await _repository.BusExistsAsync(
                dto.BusId.Value,
                dto.BranchId,
                cancellationToken);

            if (!busExists)
                throw new InvalidOperationException(
                    LocalizationService.GetMessage(MessageKeys.BusNotFound));
        }

        // Parse gender
        if (!Enum.TryParse<Gender>(dto.Gender, out var gender))
            throw new InvalidOperationException("Invalid gender");

        // Create entity
        var entity = new Student
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Gender = gender,
            IsActive = dto.IsActive,
            EnrollmentDate = dto.EnrollmentDate.HasValue 
                ? DateTime.SpecifyKind(dto.EnrollmentDate.Value, DateTimeKind.Utc) 
                : null,
            Period = dto.Period,
            Address = dto.Address,
            BranchId = dto.BranchId,
            ParentId = dto.ParentId,
            LevelId = dto.LevelId,
            ClassId = dto.ClassId,
            BusId = dto.BusId,
            WithdrawalDate = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity, cancellationToken);

        return new StudentDto
        {
            Id = created.Id,
            FirstName = created.FirstName,
            LastName = created.LastName,
            FullName = created.FullName,
            DateOfBirth = created.DateOfBirth,
            Gender = created.Gender.ToString(),
            IsActive = created.IsActive,
            EnrollmentDate = created.EnrollmentDate,
            WithdrawalDate = created.WithdrawalDate,
            Period = created.Period,
            Address = created.Address,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            ParentId = created.ParentId,
            ParentName = created.Parent?.FatherName,
            LevelId = created.LevelId,
            LevelName = created.Level?.Name,
            ClassId = created.ClassId,
            ClassName = created.Class?.Name,
            BusId = created.BusId,
            BusNumber = created.Bus?.BusName,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
