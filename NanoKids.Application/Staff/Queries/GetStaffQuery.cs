using NanoKids.Application.Common.Models;
using NanoKids.Application.Staff.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Staff.Queries;

/// <summary>
/// Query to retrieve paginated list of Staff with filters.
/// </summary>
public record GetStaffQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public Guid? RoleId { get; init; }
    public bool? IsActive { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Handler for GetStaffQuery.
/// </summary>
public class GetStaffQueryHandler
{
    private readonly IStaffRepository _repository;

    public GetStaffQueryHandler(IStaffRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<StaffDto>> Handle(
        GetStaffQuery query,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.RoleId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        var staff = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.RoleId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        var items = staff.Select(s => new StaffDto
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            FullName = s.FullName,
            Phone = s.Phone,
            HireDate = s.HireDate,
            BaseSalary = s.BaseSalary,
            DeviceUserID = s.DeviceUserID,
            IsActive = s.IsActive,
            WorkStartTime = s.WorkStartTime,
            WorkEndTime = s.WorkEndTime,
            GracePeriod = s.GracePeriod,
            Show_salary = s.Show_salary,
            Show_attend = s.Show_attend,
            Show_Leave = s.Show_Leave,
            Work_days = s.Work_days,
            RoleID = s.RoleID,
            RoleName = s.Role?.RoleName,
            UserId = s.UserId,
            BranchId = s.BranchId,
            BranchName = s.Branch.Name,
            ClassCount = s.Classes.Count(c => !c.IsDeleted),
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<StaffDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
