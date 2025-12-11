using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Student operations.
/// </summary>
public interface IStudentRepository
{
    // READ operations
    Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<Student>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        Guid? branchId,
        Guid? classId,
        Guid? levelId,
        Guid? parentId,
        bool? isActive,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        Guid? classId,
        Guid? levelId,
        Guid? parentId,
        bool? isActive,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    // WRITE operations
    Task<Student> AddAsync(Student entity, CancellationToken cancellationToken = default);
    Task<Student> UpdateAsync(Student entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    // VALIDATION helpers
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ParentExistsAsync(Guid parentId, Guid branchId, CancellationToken cancellationToken = default);
    Task<bool> LevelExistsAsync(Guid levelId, Guid branchId, CancellationToken cancellationToken = default);
    Task<bool> ClassExistsAsync(Guid classId, Guid branchId, CancellationToken cancellationToken = default);
    Task<bool> BusExistsAsync(Guid busId, Guid branchId, CancellationToken cancellationToken = default);
    Task<int> GetActiveCountAsync(Guid branchId, CancellationToken cancellationToken = default);
}
