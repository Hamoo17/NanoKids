using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Parent operations.
/// </summary>
public interface IParentRepository
{
    // READ operations
    Task<Parent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Parent>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        Guid? branchId,
        string? parentStatus,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        string? parentStatus,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    // WRITE operations
    Task<Parent> AddAsync(Parent entity, CancellationToken cancellationToken = default);
    Task<Parent> UpdateAsync(Parent entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    // VALIDATION helpers
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
