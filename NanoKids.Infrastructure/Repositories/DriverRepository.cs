using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Driver using EF Core.
/// </summary>
public class DriverRepository : IDriverRepository
{
    private readonly ApplicationDbContext _context;

    public DriverRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Drivers
            .Include(d => d.Branch)
            .Include(d => d.Buses)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Driver>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Drivers
            .Include(d => d.Branch)
            .Include(d => d.Buses)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(d => d.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(d =>
                d.DriverName.ToLower().Contains(searchLower) ||
                (d.Phone != null && d.Phone.ToLower().Contains(searchLower)) ||
                (d.IDNumber != null && d.IDNumber.ToLower().Contains(searchLower)));
        }

        return await query
            .OrderBy(d => d.DriverName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Drivers.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(d => d.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(d =>
                d.DriverName.ToLower().Contains(searchLower) ||
                (d.Phone != null && d.Phone.ToLower().Contains(searchLower)) ||
                (d.IDNumber != null && d.IDNumber.ToLower().Contains(searchLower)));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Driver> AddAsync(Driver entity, CancellationToken cancellationToken = default)
    {
        _context.Drivers.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<Driver> UpdateAsync(Driver entity, CancellationToken cancellationToken = default)
    {
        _context.Drivers.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Drivers
            .Include(d => d.Buses)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
            
        if (entity == null)
            return false;

        // Business rule: Cannot delete if has active buses
        var hasActiveBuses = entity.Buses.Any(b => !b.IsDeleted);
        if (hasActiveBuses)
            throw new InvalidOperationException(
                "Cannot delete driver with assigned buses. Please reassign buses first.");

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Drivers.AnyAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);
    }

    public async Task<bool> NameExistsAsync(
        string name, 
        Guid branchId, 
        Guid? excludeId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Drivers
            .Where(d => d.BranchId == branchId && d.DriverName == name && !d.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(d => d.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> IDNumberExistsAsync(
        string idNumber, 
        Guid branchId, 
        Guid? excludeId = null, 
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idNumber))
            return false;

        var query = _context.Drivers
            .Where(d => d.BranchId == branchId && d.IDNumber == idNumber && !d.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(d => d.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
