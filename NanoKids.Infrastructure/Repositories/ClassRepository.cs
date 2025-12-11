using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly ApplicationDbContext _context;

    public ClassRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Classes
            .Include(c => c.Branch)
            .Include(c => c.Level)
            .Include(c => c.Teacher)
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Class>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        Guid? teacherId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Classes
            .Include(c => c.Branch)
            .Include(c => c.Level)
            .Include(c => c.Teacher)
            .Include(c => c.Students)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(c => c.BranchId == branchId.Value);

        if (teacherId.HasValue)
            query = query.Where(c => c.TeacherId == teacherId.Value);

        if (isActive.HasValue)
            query = query.Where(c => c.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(searchLower) ||
                (c.Description != null && c.Description.ToLower().Contains(searchLower)));
        }

        return await query
            .OrderBy(c => c.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        Guid? teacherId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Classes.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(c => c.BranchId == branchId.Value);

        if (teacherId.HasValue)
            query = query.Where(c => c.TeacherId == teacherId.Value);

        if (isActive.HasValue)
            query = query.Where(c => c.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(searchLower) ||
                (c.Description != null && c.Description.ToLower().Contains(searchLower)));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Class> AddAsync(Class entity, CancellationToken cancellationToken = default)
    {
        _context.Classes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        // Reload with relationships
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<Class> UpdateAsync(Class entity, CancellationToken cancellationToken = default)
    {
        _context.Classes.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        // Reload with relationships
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var classEntity = await _context.Classes
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (classEntity == null)
            return false;

        // Check if class has active students
        var hasActiveStudents = classEntity.Students.Any(s => !s.IsDeleted);
        if (hasActiveStudents)
            throw new InvalidOperationException("Cannot delete a class with active students. Please reassign or remove students first.");

        classEntity.IsDeleted = true;
        classEntity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> BranchExistsAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Branches.AnyAsync(b => b.Id == branchId, cancellationToken);
    }

    public async Task<bool> LevelExistsAsync(Guid levelId, Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Levels
            .AnyAsync(l => l.Id == levelId && l.BranchId == branchId && !l.IsDeleted, cancellationToken);
    }

    public async Task<bool> TeacherExistsAsync(Guid teacherId, Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.Staff
            .AnyAsync(s => s.Id == teacherId && s.BranchId == branchId, cancellationToken);
    }
}
