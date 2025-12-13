using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for StudentAttendance operations.
/// </summary>
public interface IStudentAttendanceRepository
{
    Task<StudentAttendance?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<StudentAttendance>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        Guid? branchId,
        Guid? studentId,
        Guid? classId,
        Guid? levelId,
        DateTime? date,
        DateTime? fromDate,
        DateTime? toDate,
        AttendanceStatus? status,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        Guid? studentId,
        Guid? classId,
        Guid? levelId,
        DateTime? date,
        DateTime? fromDate,
        DateTime? toDate,
        AttendanceStatus? status,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    Task<StudentAttendance> AddAsync(StudentAttendance attendance, CancellationToken cancellationToken = default);
    Task<StudentAttendance> UpdateAsync(StudentAttendance attendance, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AttendanceExistsForDateAsync(Guid studentId, DateTime date, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentAttendance>> GetByDateRangeAsync(Guid? branchId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
