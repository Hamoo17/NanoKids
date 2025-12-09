using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace NanoKids.Infrastructure.TenantStore;

/// <summary>
/// Design-time factory for TenantStoreDbContext to support EF Core migrations
/// </summary>
public class TenantStoreDbContextFactory : IDesignTimeDbContextFactory<TenantStoreDbContext>
{
    public TenantStoreDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TenantStoreDbContext>();
        
        // Load configuration from appsettings.json
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "NanoKids"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();
        
        var connectionString = configuration.GetConnectionString("TenantStore")
            ?? throw new InvalidOperationException("TenantStore connection string is not configured");
        
        optionsBuilder.UseNpgsql(connectionString);
        
        return new TenantStoreDbContext(optionsBuilder.Options);
    }
}
