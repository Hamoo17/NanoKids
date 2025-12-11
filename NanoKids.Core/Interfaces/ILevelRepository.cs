using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Level operations.
/// </summary>
public interface ILevelRepository
{
    // READ operations
    Task<Level?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Level>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        Guid? branchId,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    // WRITE operations
    Task<Level> AddAsync(Level entity, CancellationToken cancellationToken = default);
    Task<Level> UpdateAsync(Level entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    // VALIDATION helpers
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
