using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Role using EF Core.
/// </summary>
public class RoleRepository : IRoleRepository
{
    private readonly ApplicationDbContext _context;

    public RoleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StaffRoles
            .Include(r => r.Branch)
            .Include(r => r.StaffMembers)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Role>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.StaffRoles
            .Include(r => r.Branch)
            .Include(r => r.StaffMembers)
            .AsQueryable();

        if (branchId.HasValue)
            query = query.Where(r => r.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(r => r.RoleName.ToLower().Contains(searchLower));
        }

        return await query
            .OrderBy(r => r.RoleName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? branchId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.StaffRoles.AsQueryable();

        if (branchId.HasValue)
            query = query.Where(r => r.BranchId == branchId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(r => r.RoleName.ToLower().Contains(searchLower));
        }

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Role> AddAsync(Role role, CancellationToken cancellationToken = default)
    {
        _context.StaffRoles.Add(role);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(role.Id, cancellationToken))!;
    }

    public async Task<Role> UpdateAsync(Role role, CancellationToken cancellationToken = default)
    {
        _context.StaffRoles.Update(role);
        await _context.SaveChangesAsync(cancellationToken);
        return (await GetByIdAsync(role.Id, cancellationToken))!;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var role = await _context.StaffRoles
            .Include(r => r.StaffMembers)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (role == null)
            return false;

        if (role.StaffMembers.Any(s => !s.IsDeleted))
            throw new InvalidOperationException("Cannot delete role with assigned staff members.");

        role.IsDeleted = true;
        role.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StaffRoles.AnyAsync(r => r.Id == id && !r.IsDeleted, cancellationToken);
    }

    public async Task<bool> RoleNameExistsAsync(string roleName, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.StaffRoles
            .Where(r => r.BranchId == branchId && r.RoleName == roleName && !r.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(r => r.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Role>> GetAllByBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return await _context.StaffRoles
            .Where(r => r.BranchId == branchId && !r.IsDeleted)
            .OrderBy(r => r.RoleName)
            .ToListAsync(cancellationToken);
    }
}
