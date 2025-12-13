using NanoKids.Application.Staff.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Staff.Commands;

/// <summary>
/// Command to update an existing Staff member.
/// </summary>
public record UpdateStaffCommand(Guid Id, UpdateStaffDto Dto);

/// <summary>
/// Handler for UpdateStaffCommand.
/// </summary>
public class UpdateStaffCommandHandler
{
    private readonly IStaffRepository _repository;

    public UpdateStaffCommandHandler(IStaffRepository repository)
    {
        _repository = repository;
    }

    public async Task<StaffDto?> Handle(
        UpdateStaffCommand command,
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Get existing staff
        var staff = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (staff == null)
            return null;

        // Update entity
        staff.FirstName = dto.FirstName;
        staff.LastName = dto.LastName;
        staff.Phone = dto.Phone;
        staff.HireDate = dto.HireDate.HasValue
                ? DateTime.SpecifyKind(dto.HireDate.Value, DateTimeKind.Utc)
                : null;
        staff.BaseSalary = dto.BaseSalary;
        staff.DeviceUserID = dto.DeviceUserID;
        staff.IsActive = dto.IsActive;
        staff.WorkStartTime = dto.WorkStartTime;
        staff.WorkEndTime = dto.WorkEndTime;
        staff.GracePeriod = dto.GracePeriod;
        staff.Show_salary = dto.Show_salary;
        staff.Show_attend = dto.Show_attend;
        staff.Show_Leave = dto.Show_Leave;
        staff.Work_days = dto.Work_days;
        staff.RoleID = dto.RoleID;
        staff.UserId = dto.UserId;
        staff.UpdatedAt = DateTime.UtcNow;

        // Save
        var updated = await _repository.UpdateAsync(staff, cancellationToken);

        // Map to DTO
        return new StaffDto
        {
            Id = updated.Id,
            FirstName = updated.FirstName,
            LastName = updated.LastName,
            FullName = updated.FullName,
            Phone = updated.Phone,
            HireDate = updated.HireDate,
            BaseSalary = updated.BaseSalary,
            DeviceUserID = updated.DeviceUserID,
            IsActive = updated.IsActive,
            WorkStartTime = updated.WorkStartTime,
            WorkEndTime = updated.WorkEndTime,
            GracePeriod = updated.GracePeriod,
            Show_salary = updated.Show_salary,
            Show_attend = updated.Show_attend,
            Show_Leave = updated.Show_Leave,
            Work_days = updated.Work_days,
            RoleID = updated.RoleID,
            RoleName = updated.Role?.RoleName,
            UserId = updated.UserId,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            ClassCount = updated.Classes.Count(c => !c.IsDeleted),
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
