using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for Class entity operations.
/// </summary>
public interface IClassRepository
{
    Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Class>> GetPagedAsync(int pageNumber, int pageSize, Guid? branchId, Guid? teacherId, bool? isActive, string? searchTerm, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(Guid? branchId, Guid? teacherId, bool? isActive, string? searchTerm, CancellationToken cancellationToken = default);
    Task<Class> AddAsync(Class entity, CancellationToken cancellationToken = default);
    Task<Class> UpdateAsync(Class entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> BranchExistsAsync(Guid branchId, CancellationToken cancellationToken = default);
    Task<bool> LevelExistsAsync(Guid levelId, Guid branchId, CancellationToken cancellationToken = default);
    Task<bool> TeacherExistsAsync(Guid teacherId, Guid branchId, CancellationToken cancellationToken = default);
}
