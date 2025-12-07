using Finbuckle.MultiTenant.Abstractions;
using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Models;

namespace NanoKids.Infrastructure.TenantStore;

/// <summary>
/// Custom tenant store that uses TenantStoreDbContext (which now includes Identity).
/// Implements IMultiTenantStore for Finbuckle integration.
/// </summary>
public class CustomTenantStore : IMultiTenantStore<AppTenantInfo>
{
    private readonly TenantStoreDbContext _context;

    public CustomTenantStore(TenantStoreDbContext context)
    {
        _context = context;
    }

    public async Task<AppTenantInfo?> GetAsync(string id)
    {
        return await _context.Tenants.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<AppTenantInfo?> GetByIdentifierAsync(string identifier)
    {
        return await _context.Tenants.FirstOrDefaultAsync(t => t.Identifier == identifier);
    }

    public async Task<IEnumerable<AppTenantInfo>> GetAllAsync()
    {
        return await _context.Tenants.ToListAsync();
    }

    public async Task<IEnumerable<AppTenantInfo>> GetAllAsync(int skip, int take)
    {
        var query = _context.Tenants.AsQueryable();
        
        if (skip > 0)
            query = query.Skip(skip);
        
        if (take > 0)
            query = query.Take(take);
        
        return await query.ToListAsync();
    }

    public async Task<bool> AddAsync(AppTenantInfo tenantInfo)
    {
        try
        {
            await _context.Tenants.AddAsync(tenantInfo);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateAsync(AppTenantInfo tenantInfo)
    {
        try
        {
            _context.Tenants.Update(tenantInfo);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> RemoveAsync(string identifier)
    {
        try
        {
            var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Identifier == identifier);
            if (tenant is null) return false;
            
            _context.Tenants.Remove(tenant);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
