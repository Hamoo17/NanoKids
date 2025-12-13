using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Role operations.
/// </summary>
public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Role>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default);
    
    Task<Role> AddAsync(Role role, CancellationToken cancellationToken = default);
    Task<Role> UpdateAsync(Role role, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> RoleNameExistsAsync(string roleName, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> GetAllByBranchAsync(Guid branchId, CancellationToken cancellationToken = default);
}
