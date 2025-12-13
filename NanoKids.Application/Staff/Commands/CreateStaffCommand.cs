using NanoKids.Application.Staff.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Staff.Commands;

/// <summary>
/// Command to create a new Staff member.
/// </summary>
public record CreateStaffCommand(CreateStaffDto Dto);

/// <summary>
/// Handler for CreateStaffCommand.
/// </summary>
public class CreateStaffCommandHandler
{
    private readonly IStaffRepository _repository;

    public CreateStaffCommandHandler(IStaffRepository repository)
    {
        _repository = repository;
    }

    public async Task<StaffDto> Handle(
        CreateStaffCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Create entity
        var staff = new Core.Entities.Staff
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Phone = dto.Phone,
            HireDate = dto.HireDate.HasValue
                ? DateTime.SpecifyKind(dto.HireDate.Value, DateTimeKind.Utc)
                : null,
            BaseSalary = dto.BaseSalary,
            DeviceUserID = dto.DeviceUserID,
            IsActive = dto.IsActive,
            WorkStartTime = dto.WorkStartTime,
            WorkEndTime = dto.WorkEndTime,
            GracePeriod = dto.GracePeriod,
            Show_salary = dto.Show_salary,
            Show_attend = dto.Show_attend,
            Show_Leave = dto.Show_Leave,
            Work_days = dto.Work_days,
            RoleID = dto.RoleID,
            UserId = dto.UserId,
            BranchId = dto.BranchId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Save
        var created = await _repository.AddAsync(staff, cancellationToken);

        // Map to DTO
        return new StaffDto
        {
            Id = created.Id,
            FirstName = created.FirstName,
            LastName = created.LastName,
            FullName = created.FullName,
            Phone = created.Phone,
            HireDate = created.HireDate,
            BaseSalary = created.BaseSalary,
            DeviceUserID = created.DeviceUserID,
            IsActive = created.IsActive,
            WorkStartTime = created.WorkStartTime,
            WorkEndTime = created.WorkEndTime,
            GracePeriod = created.GracePeriod,
            Show_salary = created.Show_salary,
            Show_attend = created.Show_attend,
            Show_Leave = created.Show_Leave,
            Work_days = created.Work_days,
            RoleID = created.RoleID,
            RoleName = created.Role?.RoleName,
            UserId = created.UserId,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            ClassCount = 0,
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
