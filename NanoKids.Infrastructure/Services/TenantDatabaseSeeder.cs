using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NanoKids.Core.Entities;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Seeds a tenant database with initial data.
/// Creates default admin user, roles, branch, and tenant settings.
/// </summary>
public static class TenantDatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        string tenantName,
        string adminEmail,
        ILogger logger,
        int studentLimit = 50,
        int branchLimit = 1)
    {
        logger.LogInformation("Seeding tenant database for '{TenantName}'...", tenantName);

        // Seed roles
        await SeedRolesAsync(roleManager, logger);

        // Seed default branch
        var defaultBranch = await SeedDefaultBranchAsync(dbContext, tenantName, logger);

        // Seed admin user
        await SeedAdminUserAsync(userManager, adminEmail, logger);

        // Seed tenant settings
        await SeedTenantSettingsAsync(dbContext, logger, studentLimit, branchLimit);

        logger.LogInformation("Tenant database seeded successfully for '{TenantName}'.", tenantName);
    }

    private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager, ILogger logger)
    {
        var roles = new[]
        {
            new ApplicationRole("TenantAdmin") { Description = "Full access to tenant administration" },
            new ApplicationRole("BranchManager") { Description = "Manages a single branch" },
            new ApplicationRole("Teacher") { Description = "Staff member with class management access" },
            new ApplicationRole("Staff") { Description = "Basic staff access" }
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role.Name!))
            {
                var result = await roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    logger.LogDebug("Created role: {RoleName}", role.Name);
                }
                else
                {
                    logger.LogWarning("Failed to create role {RoleName}: {Errors}", 
                        role.Name, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private static async Task<Branch> SeedDefaultBranchAsync(ApplicationDbContext dbContext, string tenantName, ILogger logger)
    {
        var existingBranch = await dbContext.Branches.FirstOrDefaultAsync();
        if (existingBranch != null)
        {
            logger.LogDebug("Default branch already exists. Skipping...");
            return existingBranch;
        }

        var defaultBranch = new Branch
        {
            Id = Guid.NewGuid(),
            Name = $"{tenantName} - Main Branch",
            Address = "123 Main Street",
            Phone = "+1234567890",
            Email = "main@branch.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Branches.Add(defaultBranch);
        await dbContext.SaveChangesAsync();

        logger.LogDebug("Created default branch: {BranchName}", defaultBranch.Name);
        return defaultBranch;
    }

    private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, string adminEmail, ILogger logger)
    {
        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin != null)
        {
            logger.LogDebug("Admin user already exists. Skipping...");
            return;
        }

        var adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Tenant",
            LastName = "Admin",
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            BranchId = null // Tenant admin has access to all branches
        };

        // Default password - should be changed on first login in production
        var result = await userManager.CreateAsync(adminUser, "Admin@123");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "TenantAdmin");
            logger.LogDebug("Created admin user: {Email}", adminEmail);
        }
        else
        {
            logger.LogWarning("Failed to create admin user: {Errors}", 
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private static async Task SeedTenantSettingsAsync(ApplicationDbContext dbContext, ILogger logger, int studentLimit, int branchLimit)
    {
        var existingSettings = await dbContext.TenantSettings.FirstOrDefaultAsync();
        if (existingSettings != null)
        {
            logger.LogDebug("Tenant settings already exist. Skipping...");
            return;
        }

        var settings = new TenantSettings
        {
            Id = Guid.NewGuid(),
            PlanId = "starter",
            StudentLimit = studentLimit,
            BranchLimit = branchLimit,
            RenewalDate = DateTime.UtcNow.AddMonths(1),
            BillingStatus = BillingStatus.Trial,
            MonthlyPrice = 0m,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.TenantSettings.Add(settings);
        await dbContext.SaveChangesAsync();

        logger.LogDebug("Created tenant settings with {StudentLimit} student limit and {BranchLimit} branch limit.", settings.StudentLimit, settings.BranchLimit);
    }
}
