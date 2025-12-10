using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Driver operations.
/// </summary>
public interface IDriverRepository
{
    // READ operations
    Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Driver>> GetPagedAsync(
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
    Task<Driver> AddAsync(Driver entity, CancellationToken cancellationToken = default);
    Task<Driver> UpdateAsync(Driver entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    // VALIDATION helpers
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> IDNumberExistsAsync(string idNumber, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
