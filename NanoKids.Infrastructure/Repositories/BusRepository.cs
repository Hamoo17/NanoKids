using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Bus using EF Core.
/// </summary>
public class BusRepository : IBusRepository
{
    private readonly ApplicationDbContext _context;

    public BusRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Bus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Buses
            .Include(b => b.Branch)
            .Include(b => b.Driver)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Bus>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        Guid? driverId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Buses
            .Include(b => b.Branch)
            .Include(b => b.Driver)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(b => b.BranchId == branchId.Value);

        if (driverId.HasValue)
            query = query.Where(b => b.DriverID == driverId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(b => b.BusName.ToLower().Contains(searchLower));
        }

        return await query
            .OrderBy(b => b.BusName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        Guid? driverId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Buses.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(b => b.BranchId == branchId.Value);

        if (driverId.HasValue)
            query = query.Where(b => b.DriverID == driverId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(b => b.BusName.ToLower().Contains(searchLower));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Bus> AddAsync(Bus entity, CancellationToken cancellationToken = default)
    {
        _context.Buses.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<Bus> UpdateAsync(Bus entity, CancellationToken cancellationToken = default)
    {
        _context.Buses.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Buses.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (entity == null)
            return false;

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Buses.AnyAsync(b => b.Id == id && !b.IsDeleted, cancellationToken);
    }

    public async Task<bool> NameExistsAsync(
        string name, 
        Guid branchId, 
        Guid? excludeId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Buses
            .Where(b => b.BranchId == branchId && b.BusName == name && !b.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(b => b.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
