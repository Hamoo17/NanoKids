using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NanoKids.Core.Models;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Seeds the central TenantStore database with initial data.
/// Creates default admin tenant and demo tenants for development.
/// </summary>
public static class TenantStoreSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TenantStoreDbContext>();

        // Ensure database is created and migrated
        await dbContext.Database.MigrateAsync();

        // Check if already seeded
        if (await dbContext.Tenants.AnyAsync())
        {
            logger.LogInformation("TenantStore already seeded. Skipping...");
            return;
        }

        logger.LogInformation("Seeding TenantStore database...");

        // Demo tenant for development/testing
        var demoTenant = new AppTenantInfo(
            Id: Guid.NewGuid().ToString(),
            Identifier: "demo",
            Name: "Demo Kindergarten"
        )
        {
            ConnectionString = "Host=localhost;Port=5432;Database=NanoKids_Tenant_Demo;Username=postgres;Password=spostgres",
            Status = TenantStatus.Active,
            AdminEmail = "admin@demo.nanokids.com",
            CreatedAt = DateTime.UtcNow
        };

        // Second demo tenant
        var happyKidsTenant = new AppTenantInfo(
            Id: Guid.NewGuid().ToString(),
            Identifier: "happykids",
            Name: "Happy Kids Nursery"
        )
        {
            ConnectionString = "Host=localhost;Port=5432;Database=NanoKids_Tenant_HappyKids;Username=postgres;Password=spostgres",
            Status = TenantStatus.Active,
            AdminEmail = "admin@happykids.nanokids.com",
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Tenants.Add(demoTenant);
        dbContext.Tenants.Add(happyKidsTenant);

        await dbContext.SaveChangesAsync();

        logger.LogInformation("TenantStore seeded with {Count} tenants.", 2);
    }
}
