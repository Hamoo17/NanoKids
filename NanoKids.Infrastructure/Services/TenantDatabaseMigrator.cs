using Finbuckle.MultiTenant.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NanoKids.Core.Models;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.Persistence;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Hosted service that automatically runs EF Core migrations and seeding on startup.
/// 1. Migrates and seeds the central TenantStoreDbContext
/// 2. Iterates all tenants and migrates/seeds each tenant's ApplicationDbContext
/// </summary>
public class TenantDatabaseMigrator : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TenantDatabaseMigrator> _logger;

    public TenantDatabaseMigrator(
        IServiceProvider serviceProvider,
        ILogger<TenantDatabaseMigrator> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        // 1. Migrate and seed the central tenant store database
        await MigrateAndSeedTenantStoreAsync(cancellationToken);
        
        // 2. Migrate and seed all tenant databases
        await MigrateAndSeedAllTenantDatabasesAsync(cancellationToken);
    }

    private async Task MigrateAndSeedTenantStoreAsync(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting TenantStore database migration and seeding...");
            
            // Seed includes migration
            await TenantStoreSeeder.SeedAsync(_serviceProvider, _logger);
            
            _logger.LogInformation("TenantStore database migration and seeding completed successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to migrate/seed TenantStore database.");
            throw;
        }
    }

    private async Task MigrateAndSeedAllTenantDatabasesAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var tenantStore = scope.ServiceProvider.GetRequiredService<IMultiTenantStore<AppTenantInfo>>();
            var tenants = await tenantStore.GetAllAsync();

            _logger.LogInformation("Found {TenantCount} tenants to migrate and seed.", tenants.Count());

            foreach (var tenant in tenants)
            {
                if (string.IsNullOrEmpty(tenant.ConnectionString))
                {
                    _logger.LogWarning("Skipping tenant '{TenantId}' - no connection string configured.", tenant.Id);
                    continue;
                }

                await MigrateAndSeedTenantDatabaseAsync(tenant, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to migrate/seed tenant databases.");
            throw;
        }
    }

    private async Task MigrateAndSeedTenantDatabaseAsync(AppTenantInfo tenant, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Migrating and seeding database for tenant '{TenantName}' ({TenantId})...", 
                tenant.Name, tenant.Id);

            // Build services for this specific tenant database
            var services = new ServiceCollection();
            
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(tenant.ConnectionString));
            
            services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();
            
            services.AddLogging();

            var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            // Migrate
            await dbContext.Database.MigrateAsync(cancellationToken);

            // Seed
            await TenantDatabaseSeeder.SeedAsync(
                dbContext,
                userManager,
                roleManager,
                tenant.Name ?? "Unknown",
                tenant.AdminEmail ?? $"admin@{tenant.Identifier}.nanokids.com",
                _logger
            );

            _logger.LogInformation("Successfully migrated and seeded database for tenant '{TenantName}'.", tenant.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to migrate/seed database for tenant '{TenantId}'.", tenant.Id);
            // Continue with other tenants instead of failing completely
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
