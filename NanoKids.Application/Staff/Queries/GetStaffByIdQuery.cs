using NanoKids.Application.Staff.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Staff.Queries;

/// <summary>
/// Query to retrieve a single Staff member by ID.
/// </summary>
public record GetStaffByIdQuery(Guid Id);

/// <summary>
/// Handler for GetStaffByIdQuery.
/// </summary>
public class GetStaffByIdQueryHandler
{
    private readonly IStaffRepository _repository;

    public GetStaffByIdQueryHandler(IStaffRepository repository)
    {
        _repository = repository;
    }

    public async Task<StaffDto?> Handle(
        GetStaffByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var staff = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (staff == null)
            return null;

        return new StaffDto
        {
            Id = staff.Id,
            FirstName = staff.FirstName,
            LastName = staff.LastName,
            FullName = staff.FullName,
            Phone = staff.Phone,
            HireDate = staff.HireDate,
            BaseSalary = staff.BaseSalary,
            DeviceUserID = staff.DeviceUserID,
            IsActive = staff.IsActive,
            WorkStartTime = staff.WorkStartTime,
            WorkEndTime = staff.WorkEndTime,
            GracePeriod = staff.GracePeriod,
            Show_salary = staff.Show_salary,
            Show_attend = staff.Show_attend,
            Show_Leave = staff.Show_Leave,
            Work_days = staff.Work_days,
            RoleID = staff.RoleID,
            RoleName = staff.Role?.RoleName,
            UserId = staff.UserId,
            BranchId = staff.BranchId,
            BranchName = staff.Branch.Name,
            ClassCount = staff.Classes.Count(c => !c.IsDeleted),
            CreatedAt = staff.CreatedAt,
            UpdatedAt = staff.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
