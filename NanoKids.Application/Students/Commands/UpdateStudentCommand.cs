using NanoKids.Application.Students.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Core.Resources;

namespace NanoKids.Application.Students.Commands;

/// <summary>
/// Command to update an existing Student.
/// </summary>
public record UpdateStudentCommand(Guid Id, UpdateStudentDto Dto);

/// <summary>
/// Handler for UpdateStudentCommand.
/// </summary>
public class UpdateStudentCommandHandler
{
    private readonly IStudentRepository _repository;

    public UpdateStudentCommandHandler(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<StudentDto?> Handle(
        UpdateStudentCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            return null;

        // Business rule validation: Check if parent exists (if provided)
        if (dto.ParentId.HasValue)
        {
            var parentExists = await _repository.ParentExistsAsync(
                dto.ParentId.Value, 
                entity.BranchId, 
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
                entity.BranchId, 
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
                entity.BranchId, 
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
                entity.BranchId, 
                cancellationToken);
            
            if (!busExists)
                throw new InvalidOperationException(
                    LocalizationService.GetMessage(MessageKeys.BusNotFound));
        }

        // Parse gender
        if (!Enum.TryParse<Gender>(dto.Gender, out var gender))
            throw new InvalidOperationException("Invalid gender");

        // Update entity properties
        entity.FirstName = dto.FirstName;
        entity.LastName = dto.LastName;
        entity.DateOfBirth = dto.DateOfBirth;
        entity.Gender = gender;
        entity.IsActive = dto.IsActive;
        entity.EnrollmentDate = dto.EnrollmentDate.HasValue 
            ? DateTime.SpecifyKind(dto.EnrollmentDate.Value, DateTimeKind.Utc) 
            : null;
        entity.WithdrawalDate = dto.WithdrawalDate.HasValue 
            ? DateTime.SpecifyKind(dto.WithdrawalDate.Value, DateTimeKind.Utc) 
            : null;
        entity.Period = dto.Period;
        entity.Address = dto.Address;
        entity.ParentId = dto.ParentId;
        entity.LevelId = dto.LevelId;
        entity.ClassId = dto.ClassId;
        entity.BusId = dto.BusId;
        entity.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(entity, cancellationToken);

        return new StudentDto
        {
            Id = updated.Id,
            FirstName = updated.FirstName,
            LastName = updated.LastName,
            FullName = updated.FullName,
            DateOfBirth = updated.DateOfBirth,
            Gender = updated.Gender.ToString(),
            IsActive = updated.IsActive,
            EnrollmentDate = updated.EnrollmentDate,
            WithdrawalDate = updated.WithdrawalDate,
            Period = updated.Period,
            Address = updated.Address,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            ParentId = updated.ParentId,
            ParentName = updated.Parent?.FatherName,
            LevelId = updated.LevelId,
            LevelName = updated.Level?.Name,
            ClassId = updated.ClassId,
            ClassName = updated.Class?.Name,
            BusId = updated.BusId,
            BusNumber = updated.Bus?.BusName,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
