using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

public class TenantSettingsRepository : ITenantSettingsRepository
{
    private readonly ApplicationDbContext _context;

    public TenantSettingsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TenantSettings?> GetSettingsAsync()
    {
        return await _context.TenantSettings.FirstOrDefaultAsync();
    }

    public async Task UpdateSettingsAsync(TenantSettings settings)
    {
        _context.TenantSettings.Update(settings);
        await _context.SaveChangesAsync();
    }
}
