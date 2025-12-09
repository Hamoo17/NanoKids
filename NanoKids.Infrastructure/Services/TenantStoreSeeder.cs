using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        // Ensure database is created and migrated
        await dbContext.Database.MigrateAsync();

        // Check if already seeded
        if (await dbContext.Tenants.AnyAsync())
        {
            logger.LogInformation("TenantStore already seeded. Skipping...");
            return;
        }

        logger.LogInformation("Seeding TenantStore database...");

        // Get connection string template
        var template = configuration.GetConnectionString("TenantTemplate")
            ?? throw new InvalidOperationException("TenantTemplate connection string is not configured");

        // Demo tenant for development/testing
        var demoTenant = new AppTenantInfo(
            Id: Guid.NewGuid().ToString(),
            Identifier: "demo",
            Name: "Demo Kindergarten"
        )
        {
            ConnectionString = $"{template};Database=NanoKids_Tenant_Demo",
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
            ConnectionString = $"{template};Database=NanoKids_Tenant_HappyKids",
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
