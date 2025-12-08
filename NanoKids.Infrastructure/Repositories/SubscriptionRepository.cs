using Microsoft.EntityFrameworkCore;
using NanoKids.Application.Subscriptions.Commands;
using NanoKids.Application.Subscriptions.Queries;
using NanoKids.Core.Entities;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Repositories;

public class SubscriptionRepository : ISubscriptionRepository, ISubscriptionWriteRepository
{
    private readonly TenantStoreDbContext _context;

    public SubscriptionRepository(TenantStoreDbContext context)
    {
        _context = context;
    }

    // ISubscriptionRepository implementation (Read operations)
    public async Task<List<Subscription>> GetAllAsync(string? tenantId = null, SubscriptionStatus? status = null)
    {
        var query = _context.Subscriptions.Include(s => s.Plan).AsQueryable();

        if (!string.IsNullOrEmpty(tenantId))
            query = query.Where(s => s.TenantId == tenantId);

        if (status.HasValue)
            query = query.Where(s => s.Status == status.Value);

        return await query.OrderByDescending(s => s.CreatedAt).ToListAsync();
    }

    public async Task<Subscription?> GetByIdAsync(Guid id)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Subscription?> GetByTenantIdAsync(string tenantId)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Where(s => s.TenantId == tenantId)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Subscription>> GetAllWithPlansAsync()
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .ToListAsync();
    }

    // ISubscriptionWriteRepository implementation (Write operations)
    public async Task<Subscription> AddAsync(Subscription subscription)
    {
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();
        return subscription;
    }

    public async Task<Subscription> UpdateAsync(Subscription subscription)
    {
        _context.Subscriptions.Update(subscription);
        await _context.SaveChangesAsync();
        return subscription;
    }

    public async Task<Plan?> GetPlanAsync(Guid planId)
    {
        return await _context.Plans.FindAsync(planId);
    }
}
