using Finbuckle.MultiTenant.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Tenants;
using NanoKids.Application.Tenants.DTOs;
using NanoKids.Core.Models;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.Persistence;
using NanoKids.Infrastructure.TenantStore;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Implementation of tenant lifecycle management service.
/// Handles CRUD operations and database provisioning for tenants.
/// </summary>
public class TenantManagementService : ITenantManagementService
{
    private readonly TenantStoreDbContext _tenantStore;
    private readonly IMultiTenantStore<AppTenantInfo> _multiTenantStore;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TenantManagementService> _logger;
    
    public TenantManagementService(
        TenantStoreDbContext tenantStore,
        IMultiTenantStore<AppTenantInfo> multiTenantStore,
        IConfiguration configuration,
        ILogger<TenantManagementService> logger)
    {
        _tenantStore = tenantStore;
        _multiTenantStore = multiTenantStore;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<TenantListItem>>> GetAllTenantsAsync(CancellationToken ct = default)
    {
        try
        {
            var tenants = await _tenantStore.Tenants
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TenantListItem
                {
                    Id = t.Id,
                    Identifier = t.Identifier,
                    Name = t.Name,
                    Status = t.Status,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync(ct);

            return Result<IEnumerable<TenantListItem>>.Ok(tenants);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all tenants");
            return Result<IEnumerable<TenantListItem>>.Fail("Failed to retrieve tenants");
        }
    }

    public async Task<Result<TenantResponse>> GetTenantByIdAsync(string tenantId, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants.FindAsync([tenantId], ct);
            if (tenant is null)
                return Result<TenantResponse>.Fail("Tenant not found");

            return Result<TenantResponse>.Ok(MapToResponse(tenant));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get tenant {TenantId}", tenantId);
            return Result<TenantResponse>.Fail("Failed to retrieve tenant");
        }
    }

    public async Task<Result<TenantResponse>> GetTenantByIdentifierAsync(string identifier, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants
                .FirstOrDefaultAsync(t => t.Identifier == identifier, ct);

            if (tenant is null)
                return Result<TenantResponse>.Fail("Tenant not found");

            return Result<TenantResponse>.Ok(MapToResponse(tenant));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get tenant by identifier {Identifier}", identifier);
            return Result<TenantResponse>.Fail("Failed to retrieve tenant");
        }
    }

    public async Task<Result<TenantResponse>> CreateTenantAsync(CreateTenantRequest request, CancellationToken ct = default)
    {
        try
        {
            // Validate identifier uniqueness
            var existing = await _tenantStore.Tenants
                .FirstOrDefaultAsync(t => t.Identifier == request.Identifier, ct);

            if (existing is not null)
                return Result<TenantResponse>.FailValidation("Tenant identifier already exists");

            // Generate connection string if not provided
            var connectionString = request.ConnectionString ?? GenerateConnectionString(request.Identifier);

            var tenant = new AppTenantInfo(
                Id: Guid.NewGuid().ToString(),
                Identifier: request.Identifier,
                Name: request.Name
            )
            {
                ConnectionString = connectionString,
                AdminEmail = request.AdminEmail,
                Status = TenantStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            _tenantStore.Tenants.Add(tenant);
            await _tenantStore.SaveChangesAsync(ct);

            _logger.LogInformation("Created tenant {TenantId} ({Identifier})", tenant.Id, tenant.Identifier);

            // Provision database
            var provisionResult = await ProvisionTenantDatabaseAsync(tenant.Id, request.StudentLimit, request.BranchLimit, ct);
            if (!provisionResult.Success)
            {
                _logger.LogWarning("Tenant created but database provisioning failed: {Error}", provisionResult.Error);
            }

            return Result<TenantResponse>.Ok(MapToResponse(tenant));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create tenant {Identifier}", request.Identifier);
            return Result<TenantResponse>.Fail("Failed to create tenant");
        }
    }

    public async Task<Result<TenantResponse>> UpdateTenantAsync(string tenantId, UpdateTenantRequest request, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants.FindAsync([tenantId], ct);
            if (tenant is null)
                return Result<TenantResponse>.Fail("Tenant not found");

            // Update using record 'with' expression pattern for properties that can change
            // Note: AppTenantInfo properties with setters can be modified directly
            if (request.Name is not null)
            {
                // Since TenantInfo.Name is init-only from base, we need to handle this
                // For now, we'll update the mutable properties
            }
            
            if (request.AdminEmail is not null)
                tenant.AdminEmail = request.AdminEmail;
            
            if (request.Status.HasValue)
                tenant.Status = request.Status.Value;

            await _tenantStore.SaveChangesAsync(ct);

            _logger.LogInformation("Updated tenant {TenantId}", tenantId);
            return Result<TenantResponse>.Ok(MapToResponse(tenant));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update tenant {TenantId}", tenantId);
            return Result<TenantResponse>.Fail("Failed to update tenant");
        }
    }

    public async Task<Result> SuspendTenantAsync(string tenantId, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants.FindAsync([tenantId], ct);
            if (tenant is null)
                return Result.Fail("Tenant not found");

            tenant.Status = TenantStatus.Suspended;
            await _tenantStore.SaveChangesAsync(ct);

            _logger.LogInformation("Suspended tenant {TenantId}", tenantId);
            return Result.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to suspend tenant {TenantId}", tenantId);
            return Result.Fail("Failed to suspend tenant");
        }
    }

    public async Task<Result> ActivateTenantAsync(string tenantId, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants.FindAsync([tenantId], ct);
            if (tenant is null)
                return Result.Fail("Tenant not found");

            tenant.Status = TenantStatus.Active;
            await _tenantStore.SaveChangesAsync(ct);

            _logger.LogInformation("Activated tenant {TenantId}", tenantId);
            return Result.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to activate tenant {TenantId}", tenantId);
            return Result.Fail("Failed to activate tenant");
        }
    }

    public async Task<Result> CancelTenantAsync(string tenantId, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants.FindAsync([tenantId], ct);
            if (tenant is null)
                return Result.Fail("Tenant not found");

            tenant.Status = TenantStatus.Cancelled;
            await _tenantStore.SaveChangesAsync(ct);

            _logger.LogInformation("Cancelled tenant {TenantId}", tenantId);
            return Result.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cancel tenant {TenantId}", tenantId);
            return Result.Fail("Failed to cancel tenant");
        }
    }

    public async Task<Result> DeleteTenantAsync(string tenantId, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants.FindAsync([tenantId], ct);
            if (tenant is null)
                return Result.Fail("Tenant not found");

            // Optional: Drop the tenant database
            if (!string.IsNullOrEmpty(tenant.ConnectionString))
            {
                try
                {
                    var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                    optionsBuilder.UseNpgsql(tenant.ConnectionString);
                    await using var dbContext = new ApplicationDbContext(optionsBuilder.Options);
                    await dbContext.Database.EnsureDeletedAsync(ct);
                    _logger.LogInformation("Deleted database for tenant {TenantId}", tenantId);
                }
                catch (Exception dbEx)
                {
                    _logger.LogWarning(dbEx, "Failed to delete database for tenant {TenantId}", tenantId);
                }
            }

            _tenantStore.Tenants.Remove(tenant);
            await _tenantStore.SaveChangesAsync(ct);

            _logger.LogInformation("Deleted tenant {TenantId}", tenantId);
            return Result.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete tenant {TenantId}", tenantId);
            return Result.Fail("Failed to delete tenant");
        }
    }

    public async Task<Result<TenantStatsResponse>> GetTenantStatsAsync(CancellationToken ct = default)
    {
        try
        {
            var tenants = await _tenantStore.Tenants.ToListAsync(ct);

            var stats = new TenantStatsResponse
            {
                TotalTenants = tenants.Count,
                ActiveTenants = tenants.Count(t => t.Status == TenantStatus.Active),
                SuspendedTenants = tenants.Count(t => t.Status == TenantStatus.Suspended),
                CancelledTenants = tenants.Count(t => t.Status == TenantStatus.Cancelled)
            };

            return Result<TenantStatsResponse>.Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get tenant stats");
            return Result<TenantStatsResponse>.Fail("Failed to retrieve tenant statistics");
        }
    }

    public async Task<Result> ProvisionTenantDatabaseAsync(string tenantId, int studentLimit = 50, int branchLimit = 1, CancellationToken ct = default)
    {
        try
        {
            var tenant = await _tenantStore.Tenants.FindAsync([tenantId], ct);
            if (tenant is null)
                return Result.Fail("Tenant not found");

            if (string.IsNullOrEmpty(tenant.ConnectionString))
                return Result.Fail("Tenant has no connection string configured");

            _logger.LogInformation("Provisioning database for tenant {TenantId}...", tenantId);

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
            await dbContext.Database.MigrateAsync(ct);

            // Seed
            await TenantDatabaseSeeder.SeedAsync(
                dbContext,
                userManager,
                roleManager,
                tenant.Name ?? "Unknown",
                tenant.AdminEmail ?? $"admin@{tenant.Identifier}.nanokids.com",
                _logger,
                studentLimit,
                branchLimit
            );

            _logger.LogInformation("Successfully provisioned database for tenant {TenantId}", tenantId);
            return Result.Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to provision database for tenant {TenantId}", tenantId);
            return Result.Fail($"Failed to provision database: {ex.Message}");
        }
    }

    private string GenerateConnectionString(string identifier)
    {
        // Get base connection string template from config
        var baseConnectionString = _configuration.GetConnectionString("TenantTemplate") 
            ?? throw new InvalidOperationException("TenantTemplate connection string is not configured");
        
        // Replace database name
        var dbName = $"NanoKids_Tenant_{identifier}";
        
        // Parse and rebuild connection string with new database
        if (baseConnectionString.Contains("Database="))
        {
            // Replace existing database
            var parts = baseConnectionString.Split(';');
            var newParts = parts.Select(p => 
                p.TrimStart().StartsWith("Database=", StringComparison.OrdinalIgnoreCase) 
                    ? $"Database={dbName}" 
                    : p);
            return string.Join(";", newParts);
        }
        else
        {
            // Add database
            return $"{baseConnectionString};Database={dbName}";
        }
    }

    private static TenantResponse MapToResponse(AppTenantInfo tenant) => new()
    {
        Id = tenant.Id,
        Identifier = tenant.Identifier,
        Name = tenant.Name,
        AdminEmail = tenant.AdminEmail,
        Status = tenant.Status,
        CreatedAt = tenant.CreatedAt,
        HasDatabase = !string.IsNullOrEmpty(tenant.ConnectionString)
    };
}
