using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Seeds the master tenant store database with roles and admin user.
/// Runs automatically on application startup.
/// </summary>
public class MasterDatabaseSeeder : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MasterDatabaseSeeder> _logger;

    public MasterDatabaseSeeder(IServiceProvider serviceProvider, ILogger<MasterDatabaseSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TenantStoreDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<MasterUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<MasterRole>>();

        _logger.LogInformation("Starting master database migration and seeding...");

        // Apply migrations
        await context.Database.MigrateAsync(cancellationToken);

        // Seed roles
        await SeedRolesAsync(roleManager);

        // Seed admin user
        await SeedAdminUserAsync(userManager);

        _logger.LogInformation("Master database seeding completed.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task SeedRolesAsync(RoleManager<MasterRole> roleManager)
    {
        var roles = new[]
        {
            new MasterRole(MasterRoles.SuperAdmin, "Full system access - manage tenants, subscriptions, and settings"),
            new MasterRole(MasterRoles.CustomerServices, "Customer support - view tenants and assist with issues")
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role.Name!))
            {
                var result = await roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    _logger.LogInformation("Created role: {RoleName}", role.Name);
                }
                else
                {
                    _logger.LogError("Failed to create role {RoleName}: {Errors}", 
                        role.Name, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private async Task SeedAdminUserAsync(UserManager<MasterUser> userManager)
    {
        const string adminEmail = "admin@nanokids.com";
        const string adminPassword = "Admin@123";

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin is not null)
        {
            _logger.LogInformation("Admin user already exists: {Email}", adminEmail);
            return;
        }

        var adminUser = new MasterUser
        {
            Id = Guid.NewGuid(),
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "Administrator",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, MasterRoles.SuperAdmin);
            _logger.LogInformation("Created admin user: {Email} with role {Role}", adminEmail, MasterRoles.SuperAdmin);
        }
        else
        {
            _logger.LogError("Failed to create admin user: {Errors}", 
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
