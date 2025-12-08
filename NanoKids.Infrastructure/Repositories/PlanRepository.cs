using Microsoft.EntityFrameworkCore;
using NanoKids.Application.Plans.Commands;
using NanoKids.Application.Plans.Queries;
using NanoKids.Core.Entities;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Repositories;

public class PlanRepository : IPlanRepository, IPlanWriteRepository
{
    private readonly TenantStoreDbContext _context;

    public PlanRepository(TenantStoreDbContext context)
    {
        _context = context;
    }

    // Read operations
    public async Task<List<Plan>> GetPlansAsync(bool? isActive = null, bool? isFeatured = null)
    {
        var query = _context.Plans.AsQueryable();

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        if (isFeatured.HasValue)
            query = query.Where(p => p.IsFeatured == isFeatured.Value);

        return await query
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.RegularPrice)
            .ToListAsync();
    }

    public async Task<Plan?> GetByIdAsync(Guid id)
    {
        return await _context.Plans.FindAsync(id);
    }

    // Write operations
    public async Task<Plan> AddAsync(Plan plan)
    {
        _context.Plans.Add(plan);
        await _context.SaveChangesAsync();
        return plan;
    }

    public async Task<Plan> UpdateAsync(Plan plan)
    {
        _context.Plans.Update(plan);
        await _context.SaveChangesAsync();
        return plan;
    }

    public async Task DeleteAsync(Guid id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null)
            throw new InvalidOperationException($"Plan with ID {id} not found");

        _context.Plans.Remove(plan);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasActiveSubscriptionsAsync(Guid planId)
    {
        return await _context.Subscriptions.AnyAsync(s => s.PlanId == planId);
    }
}
