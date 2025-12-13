using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for StudentAttendance using EF Core.
/// </summary>
public class StudentAttendanceRepository : IStudentAttendanceRepository
{
    private readonly ApplicationDbContext _context;

    public StudentAttendanceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StudentAttendance?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StudentAttendances
            .Include(a => a.Student)
                .ThenInclude(s => s.Class)
            .Include(a => a.Student)
                .ThenInclude(s => s.Level)
            .Include(a => a.Branch)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<StudentAttendance>> GetPagedAsync(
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
        CancellationToken cancellationToken = default)
    {
        var query = _context.StudentAttendances
            .Include(a => a.Student)
                .ThenInclude(s => s.Class)
            .Include(a => a.Student)
                .ThenInclude(s => s.Level)
            .Include(a => a.Branch)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(a => a.BranchId == branchId.Value);

        if (studentId.HasValue)
            query = query.Where(a => a.StudentId == studentId.Value);

        if (classId.HasValue)
            query = query.Where(a => a.Student.ClassId == classId.Value);

        if (levelId.HasValue)
            query = query.Where(a => a.Student.LevelId == levelId.Value);

        if (date.HasValue)
        {
            var dateOnly = DateOnly.FromDateTime(date.Value);
            query = query.Where(a => DateOnly.FromDateTime(a.Date) == dateOnly);
        }

        if (fromDate.HasValue && toDate.HasValue)
        {
            var startDateOnly = DateOnly.FromDateTime(fromDate.Value);
            var endDateOnly = DateOnly.FromDateTime(toDate.Value);
            query = query.Where(a => 
                DateOnly.FromDateTime(a.Date) >= startDateOnly && 
                DateOnly.FromDateTime(a.Date) <= endDateOnly);
        }

        if (status.HasValue)
            query = query.Where(a => a.Attendance_Status == status.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(a =>
                a.Student.FirstName.ToLower().Contains(searchLower) ||
                a.Student.LastName.ToLower().Contains(searchLower) ||
                (a.Reason != null && a.Reason.ToLower().Contains(searchLower)));
        }

        return await query
            .OrderByDescending(a => a.Date)
            .ThenBy(a => a.Student.FirstName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        Guid? studentId,
        Guid? classId,
        Guid? levelId,
        DateTime? date,
        DateTime? fromDate,
        DateTime? toDate,
        AttendanceStatus? status,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.StudentAttendances.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(a => a.BranchId == branchId.Value);

        if (studentId.HasValue)
            query = query.Where(a => a.StudentId == studentId.Value);

        if (classId.HasValue)
            query = query.Where(a => a.Student.ClassId == classId.Value);

        if (levelId.HasValue)
            query = query.Where(a => a.Student.LevelId == levelId.Value);

        if (date.HasValue)
        {
            var dateOnly = DateOnly.FromDateTime(date.Value);
            query = query.Where(a => DateOnly.FromDateTime(a.Date) == dateOnly);
        }

        if (fromDate.HasValue && toDate.HasValue)
        {
            var startDateOnly = DateOnly.FromDateTime(fromDate.Value);
            var endDateOnly = DateOnly.FromDateTime(toDate.Value);
            query = query.Where(a => 
                DateOnly.FromDateTime(a.Date) >= startDateOnly && 
                DateOnly.FromDateTime(a.Date) <= endDateOnly);
        }

        if (status.HasValue)
            query = query.Where(a => a.Attendance_Status == status.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(a =>
                a.Student.FirstName.ToLower().Contains(searchLower) ||
                a.Student.LastName.ToLower().Contains(searchLower) ||
                (a.Reason != null && a.Reason.ToLower().Contains(searchLower)));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<StudentAttendance> AddAsync(StudentAttendance attendance, CancellationToken cancellationToken = default)
    {
        _context.StudentAttendances.Add(attendance);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(attendance.Id, cancellationToken))!;
    }

    public async Task<StudentAttendance> UpdateAsync(StudentAttendance attendance, CancellationToken cancellationToken = default)
    {
        _context.StudentAttendances.Update(attendance);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(attendance.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var attendance = await _context.StudentAttendances
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (attendance == null)
            return false;

        attendance.IsDeleted = true;
        attendance.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StudentAttendances
            .AnyAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);
    }

    public async Task<bool> AttendanceExistsForDateAsync(
        Guid studentId,
        DateTime date,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var dateOnly = DateOnly.FromDateTime(date);
        var query = _context.StudentAttendances
            .Where(a => a.StudentId == studentId && DateOnly.FromDateTime(a.Date) == dateOnly && !a.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(a => a.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StudentAttendance>> GetByDateRangeAsync(
        Guid? branchId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var startDateOnly = DateOnly.FromDateTime(startDate);
        var endDateOnly = DateOnly.FromDateTime(endDate);
        var query = _context.StudentAttendances
            .Include(a => a.Student)
            .Include(a => a.Branch)
            .Where(a => DateOnly.FromDateTime(a.Date) >= startDateOnly && DateOnly.FromDateTime(a.Date) <= endDateOnly);

        if (branchId.HasValue)
            query = query.Where(a => a.BranchId == branchId.Value);

        return await query
            .OrderBy(a => a.Date)
            .ThenBy(a => a.Student.FirstName)
            .ToListAsync(cancellationToken);
    }
}
