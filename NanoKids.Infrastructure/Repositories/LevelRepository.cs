using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Level using EF Core.
/// </summary>
public class LevelRepository : ILevelRepository
{
    private readonly ApplicationDbContext _context;

    public LevelRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Level?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Levels
            .Include(l => l.Branch)
            .Include(l => l.Classes)
            .Include(l => l.Students)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Level>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Levels
            .Include(l => l.Branch)
            .Include(l => l.Classes)
            .Include(l => l.Students)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(l => l.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(l => l.Name.ToLower().Contains(searchLower));
        }

        return await query
            .OrderBy(l => l.Name)
            .ThenByDescending(l => l.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Levels.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(l => l.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(l => l.Name.ToLower().Contains(searchLower));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Level> AddAsync(Level entity, CancellationToken cancellationToken = default)
    {
        _context.Levels.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<Level> UpdateAsync(Level entity, CancellationToken cancellationToken = default)
    {
        _context.Levels.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Levels
            .Include(l => l.Classes)
            .Include(l => l.Students)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (entity == null)
            return false;

        var hasActiveClasses = entity.Classes.Any(c => !c.IsDeleted);
        if (hasActiveClasses)
            throw new InvalidOperationException(
                "Cannot delete level with active classes. Please remove or reassign classes first.");

        var hasActiveStudents = entity.Students.Any(s => !s.IsDeleted);
        if (hasActiveStudents)
            throw new InvalidOperationException(
                "Cannot delete level with active students. Please remove or reassign students first.");

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Levels
            .AnyAsync(l => l.Id == id && !l.IsDeleted, cancellationToken);
    }

    public async Task<bool> NameExistsAsync(
        string name, 
        Guid branchId, 
        Guid? excludeId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Levels
            .Where(l => l.BranchId == branchId && l.Name == name && !l.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(l => l.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
