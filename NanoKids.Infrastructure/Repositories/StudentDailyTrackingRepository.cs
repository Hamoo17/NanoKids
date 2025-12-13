using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for StudentDailyTracking using EF Core.
/// </summary>
public class StudentDailyTrackingRepository : IStudentDailyTrackingRepository
{
    private readonly ApplicationDbContext _context;

    public StudentDailyTrackingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StudentDailyTracking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StudentDailyTrackings
            .Include(t => t.Student)
            .Include(t => t.Branch)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<StudentDailyTracking>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        Guid? studentId,
        DateTime? trackingDate,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.StudentDailyTrackings
            .Include(t => t.Student)
            .Include(t => t.Branch)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(t => t.BranchId == branchId.Value);

        if (studentId.HasValue)
            query = query.Where(t => t.StudentId == studentId.Value);

        if (trackingDate.HasValue)
            query = query.Where(t => t.TrackingDate.Date == trackingDate.Value.Date);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(t =>
                t.Student.FirstName.ToLower().Contains(searchLower) ||
                t.Student.LastName.ToLower().Contains(searchLower) ||
                (t.Notes != null && t.Notes.ToLower().Contains(searchLower)));
        }

        return await query
            .OrderByDescending(t => t.TrackingDate)
            .ThenBy(t => t.Student.FirstName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        Guid? studentId,
        DateTime? trackingDate,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.StudentDailyTrackings.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(t => t.BranchId == branchId.Value);

        if (studentId.HasValue)
            query = query.Where(t => t.StudentId == studentId.Value);

        if (trackingDate.HasValue)
            query = query.Where(t => t.TrackingDate.Date == trackingDate.Value.Date);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(t =>
                t.Student.FirstName.ToLower().Contains(searchLower) ||
                t.Student.LastName.ToLower().Contains(searchLower) ||
                (t.Notes != null && t.Notes.ToLower().Contains(searchLower)));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<StudentDailyTracking> AddAsync(StudentDailyTracking tracking, CancellationToken cancellationToken = default)
    {
        _context.StudentDailyTrackings.Add(tracking);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(tracking.Id, cancellationToken))!;
    }

    public async Task<StudentDailyTracking> UpdateAsync(StudentDailyTracking tracking, CancellationToken cancellationToken = default)
    {
        _context.StudentDailyTrackings.Update(tracking);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(tracking.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tracking = await _context.StudentDailyTrackings
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tracking == null)
            return false;

        tracking.IsDeleted = true;
        tracking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StudentDailyTrackings
            .AnyAsync(t => t.Id == id && !t.IsDeleted, cancellationToken);
    }

    public async Task<bool> TrackingExistsForDateAsync(
        Guid studentId,
        DateTime date,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.StudentDailyTrackings
            .Where(t => t.StudentId == studentId && t.TrackingDate.Date == date.Date && !t.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(t => t.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
