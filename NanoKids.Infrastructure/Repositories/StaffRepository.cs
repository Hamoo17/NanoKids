using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Staff using EF Core.
/// </summary>
public class StaffRepository : IStaffRepository
{
    private readonly ApplicationDbContext _context;

    public StaffRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Staff?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .Include(s => s.Branch)
            .Include(s => s.Role)
            .Include(s => s.Classes)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Staff>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        Guid? roleId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Staff
            .Include(s => s.Branch)
            .Include(s => s.Role)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(s => s.BranchId == branchId.Value);

        if (roleId.HasValue)
            query = query.Where(s => s.RoleID == roleId.Value);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(searchLower) ||
                s.LastName.ToLower().Contains(searchLower) ||
                (s.Phone != null && s.Phone.Contains(searchTerm)));
        }

        return await query
            .OrderBy(s => s.FirstName)
            .ThenBy(s => s.LastName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        Guid? roleId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Staff.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(s => s.BranchId == branchId.Value);

        if (roleId.HasValue)
            query = query.Where(s => s.RoleID == roleId.Value);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(searchLower) ||
                s.LastName.ToLower().Contains(searchLower) ||
                (s.Phone != null && s.Phone.Contains(searchTerm)));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Staff> AddAsync(Staff staff, CancellationToken cancellationToken = default)
    {
        _context.Staff.Add(staff);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(staff.Id, cancellationToken))!;
    }

    public async Task<Staff> UpdateAsync(Staff staff, CancellationToken cancellationToken = default)
    {
        _context.Staff.Update(staff);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(staff.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var staff = await _context.Staff.FindAsync(new object[] { id }, cancellationToken);

        if (staff == null)
            return false;

        staff.IsDeleted = true;
        staff.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Staff.AnyAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<Staff>> GetAllByBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .Include(s => s.Role)
            .Where(s => s.BranchId == branchId && !s.IsDeleted)
            .OrderBy(s => s.FirstName)
            .ThenBy(s => s.LastName)
            .ToListAsync(cancellationToken);
    }
}
