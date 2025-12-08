using Microsoft.EntityFrameworkCore;
using NanoKids.Application.Landing.Queries;
using NanoKids.Core.Entities;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Repositories;

public class LandingContentRepository : ILandingContentRepository
{
    private readonly TenantStoreDbContext _context;

    public LandingContentRepository(TenantStoreDbContext context)
    {
        _context = context;
    }

    public async Task<LandingHero?> GetHeroAsync()
    {
        return await _context.LandingHeroes
            .Where(h => h.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<List<LandingFeature>> GetFeaturesAsync()
    {
        return await _context.LandingFeatures
            .Where(f => f.IsActive)
            .OrderBy(f => f.DisplayOrder)
            .ToListAsync();
    }

    public async Task<List<LandingTestimonial>> GetTestimonialsAsync()
    {
        return await _context.LandingTestimonials
            .Where(t => t.IsActive)
            .OrderBy(t => t.DisplayOrder)
            .ToListAsync();
    }

    public async Task<List<LandingFaq>> GetFaqsAsync()
    {
        return await _context.LandingFaqs
            .Where(f => f.IsActive)
            .OrderBy(f => f.DisplayOrder)
            .ToListAsync();
    }

    public async Task<List<LandingStatistic>> GetStatisticsAsync()
    {
        return await _context.LandingStatistics
            .Where(s => s.IsActive)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }

    public async Task<LandingCta?> GetCtaAsync(string section = "default")
    {
        return await _context.LandingCtas
            .Where(c => c.IsActive && c.Section == section)
            .FirstOrDefaultAsync();
    }

    public async Task<LandingSeo?> GetSeoAsync()
    {
        return await _context.LandingSeo
            .FirstOrDefaultAsync();
    }
}
