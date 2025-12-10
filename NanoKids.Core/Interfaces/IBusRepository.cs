using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Bus operations.
/// </summary>
public interface IBusRepository
{
    // READ operations
    Task<Bus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Bus>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        Guid? branchId,
        Guid? driverId,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        Guid? driverId,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    // WRITE operations
    Task<Bus> AddAsync(Bus entity, CancellationToken cancellationToken = default);
    Task<Bus> UpdateAsync(Bus entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    // VALIDATION helpers
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
