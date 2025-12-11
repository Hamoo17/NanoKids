using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Student using EF Core.
/// </summary>
public class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _context;

    public StudentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // ========================================
    // READ OPERATIONS
    // ========================================

    public async Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .Include(s => s.Branch)
            .Include(s => s.Parent)
            .Include(s => s.Level)
            .Include(s => s.Class)
            .Include(s => s.Bus)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Student>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        Guid? classId,
        Guid? levelId,
        Guid? parentId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Students
            .Include(s => s.Branch)
            .Include(s => s.Parent)
            .Include(s => s.Level)
            .Include(s => s.Class)
            .Include(s => s.Bus)
            .AsQueryable();

        // Apply filters
        if (branchId.HasValue)
            query = query.Where(s => s.BranchId == branchId.Value);

        if (classId.HasValue)
            query = query.Where(s => s.ClassId == classId.Value);

        if (levelId.HasValue)
            query = query.Where(s => s.LevelId == levelId.Value);

        if (parentId.HasValue)
            query = query.Where(s => s.ParentId == parentId.Value);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(searchLower) ||
                s.LastName.ToLower().Contains(searchLower) ||
                (s.Parent != null && s.Parent.FatherName.ToLower().Contains(searchLower)));
        }

        return await query
            .OrderBy(s => s.FirstName)
            .ThenBy(s => s.LastName)
            .ThenByDescending(s => s.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        Guid? classId,
        Guid? levelId,
        Guid? parentId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Students.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(s => s.BranchId == branchId.Value);

        if (classId.HasValue)
            query = query.Where(s => s.ClassId == classId.Value);

        if (levelId.HasValue)
            query = query.Where(s => s.LevelId == levelId.Value);

        if (parentId.HasValue)
            query = query.Where(s => s.ParentId == parentId.Value);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(searchLower) ||
                s.LastName.ToLower().Contains(searchLower) ||
                (s.Parent != null && s.Parent.FatherName.ToLower().Contains(searchLower)));
        }

        return await query.CountAsync(cancellationToken);
    }

    // ========================================
    // WRITE OPERATIONS
    // ========================================

    public async Task<Student> AddAsync(Student entity, CancellationToken cancellationToken = default)
    {
        _context.Students.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<Student> UpdateAsync(Student entity, CancellationToken cancellationToken = default)
    {
        _context.Students.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (entity == null)
            return false;

        // Soft delete
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    // ========================================
    // VALIDATION HELPERS
    // ========================================

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .AnyAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);
    }

    public async Task<bool> ParentExistsAsync(Guid parentId, Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Parents
            .AnyAsync(p => p.Id == parentId && p.BranchId == branchId && !p.IsDeleted, cancellationToken);
    }

    public async Task<bool> LevelExistsAsync(Guid levelId, Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Levels
            .AnyAsync(l => l.Id == levelId && l.BranchId == branchId && !l.IsDeleted, cancellationToken);
    }

    public async Task<bool> ClassExistsAsync(Guid classId, Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .AnyAsync(c => c.Id == classId && c.BranchId == branchId && !c.IsDeleted, cancellationToken);
    }

    public async Task<bool> BusExistsAsync(Guid busId, Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Buses
            .AnyAsync(b => b.Id == busId && b.BranchId == branchId && !b.IsDeleted, cancellationToken);
    }

    public async Task<int> GetActiveCountAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Students
            .CountAsync(s => s.BranchId == branchId && s.IsActive && !s.IsDeleted, cancellationToken);
    }
}
