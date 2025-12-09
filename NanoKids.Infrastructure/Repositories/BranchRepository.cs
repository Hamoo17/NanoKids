using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

public class BranchRepository : IBranchRepository
{
    private readonly ApplicationDbContext _context;

    public BranchRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Branch?> GetByIdAsync(Guid id)
    {
        return await _context.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<(IEnumerable<Branch> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        bool? isActive = null,
        string? searchTerm = null)
    {
        var query = _context.Branches.AsNoTracking();

        if (isActive.HasValue)
            query = query.Where(b => b.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(b => b.Name.Contains(searchTerm) || 
                                    (b.Address != null && b.Address.Contains(searchTerm)));

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(b => b.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<Branch>> GetAllActiveAsync()
    {
        return await _context.Branches
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Branch>> GetUserBranchesAsync(Guid? userBranchId)
    {
        // If userBranchId is null, user has access to all branches (Tenant Admin)
        if (userBranchId == null)
        {
            return await GetAllActiveAsync();
        }

        // Otherwise, return only the user's assigned branch
        var branch = await _context.Branches
            .AsNoTracking()
            .Where(b => b.Id == userBranchId && b.IsActive)
            .ToListAsync();

        return branch;
    }

    public async Task<int> GetActiveBranchCountAsync()
    {
        // Count ALL branches regardless of status for subscription limit enforcement
        return await _context.Branches.CountAsync();
    }

    public async Task<bool> CanDeleteBranchAsync(Guid branchId)
    {
        // Check if branch has any associated data
        var hasStudents = await _context.Students.AnyAsync(s => s.BranchId == branchId);
        if (hasStudents) return false;

        var hasClasses = await _context.Classes.AnyAsync(c => c.BranchId == branchId);
        if (hasClasses) return false;

        var hasUsers = await _context.Users.AnyAsync(u => u.BranchId == branchId);
        if (hasUsers) return false;

        return true;
    }

    public async Task<Branch> AddAsync(Branch branch)
    {
        _context.Branches.Add(branch);
        await _context.SaveChangesAsync();
        return branch;
    }

    public async Task UpdateAsync(Branch branch)
    {
        _context.Branches.Update(branch);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Branch branch)
    {
        _context.Branches.Remove(branch);
        await _context.SaveChangesAsync();
    }
}
