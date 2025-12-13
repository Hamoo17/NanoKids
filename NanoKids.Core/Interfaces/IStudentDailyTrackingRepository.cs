using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for StudentDailyTracking operations.
/// </summary>
public interface IStudentDailyTrackingRepository
{
    Task<StudentDailyTracking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentDailyTracking>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        Guid? studentId,
        DateTime? trackingDate,
        string? searchTerm,
        CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(
        Guid? branchId,
        Guid? studentId,
        DateTime? trackingDate,
        string? searchTerm,
        CancellationToken cancellationToken = default);
    Task<StudentDailyTracking> AddAsync(StudentDailyTracking tracking, CancellationToken cancellationToken = default);
    Task<StudentDailyTracking> UpdateAsync(StudentDailyTracking tracking, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> TrackingExistsForDateAsync(Guid studentId, DateTime date, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
