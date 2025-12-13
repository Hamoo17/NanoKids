using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Staff operations.
/// </summary>
public interface IStaffRepository
{
    Task<Staff?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Staff>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        Guid? roleId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        Guid? roleId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default);
    
    Task<Staff> AddAsync(Staff staff, CancellationToken cancellationToken = default);
    Task<Staff> UpdateAsync(Staff staff, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Staff>> GetAllByBranchAsync(Guid branchId, CancellationToken cancellationToken = default);
}
