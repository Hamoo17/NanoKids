using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Parent using EF Core.
/// </summary>
public class ParentRepository : IParentRepository
{
    private readonly ApplicationDbContext _context;

    public ParentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // ========================================
    // READ OPERATIONS
    // ========================================

    public async Task<Parent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Parents
            .Include(p => p.Branch)
            .Include(p => p.Students)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Parent>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        string? parentStatus,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Parents
            .Include(p => p.Branch)
            .Include(p => p.Students)
            .AsQueryable();

        // Apply filters
        if (branchId.HasValue)
            query = query.Where(p => p.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(parentStatus))
        {
            if (Enum.TryParse<ParentStatus>(parentStatus, out var status))
                query = query.Where(p => p.ParentStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(p =>
                p.FatherName.ToLower().Contains(searchLower) ||
                (p.MotherName != null && p.MotherName.ToLower().Contains(searchLower)) ||
                (p.FatherEmail != null && p.FatherEmail.ToLower().Contains(searchLower)) ||
                (p.FatherPhone != null && p.FatherPhone.Contains(searchTerm)));
        }

        return await query
            .OrderBy(p => p.FatherName)
            .ThenByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        string? parentStatus,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Parents.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(p => p.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(parentStatus))
        {
            if (Enum.TryParse<ParentStatus>(parentStatus, out var status))
                query = query.Where(p => p.ParentStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(p =>
                p.FatherName.ToLower().Contains(searchLower) ||
                (p.MotherName != null && p.MotherName.ToLower().Contains(searchLower)) ||
                (p.FatherEmail != null && p.FatherEmail.ToLower().Contains(searchLower)) ||
                (p.FatherPhone != null && p.FatherPhone.Contains(searchTerm)));
        }

        return await query.CountAsync(cancellationToken);
    }

    // ========================================
    // WRITE OPERATIONS
    // ========================================

    public async Task<Parent> AddAsync(Parent entity, CancellationToken cancellationToken = default)
    {
        _context.Parents.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<Parent> UpdateAsync(Parent entity, CancellationToken cancellationToken = default)
    {
        _context.Parents.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Parents
            .Include(p => p.Students)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (entity == null)
            return false;

        // Business rule: Cannot delete if has active students
        var hasActiveStudents = entity.Students.Any(s => s.IsActive && !s.IsDeleted);
        if (hasActiveStudents)
            throw new InvalidOperationException(
                "Cannot delete parent with active students. Please deactivate or reassign students first.");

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
        return await _context.Parents
            .AnyAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(
        string email, 
        Guid branchId, 
        Guid? excludeId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Parents
            .Where(p => p.BranchId == branchId && p.FatherEmail == email && !p.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
