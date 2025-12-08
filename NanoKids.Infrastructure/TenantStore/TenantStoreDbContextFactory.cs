using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NanoKids.Infrastructure.TenantStore;

/// <summary>
/// Design-time factory for TenantStoreDbContext to support EF Core migrations
/// </summary>
public class TenantStoreDbContextFactory : IDesignTimeDbContextFactory<TenantStoreDbContext>
{
    public TenantStoreDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TenantStoreDbContext>();
        
        // Use a connection string from environment or default localhost
        var connectionString = Environment.GetEnvironmentVariable("TENANT_STORE_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=NanoKids_TenantStore;Username=postgres;Password=spostgres";
        
        optionsBuilder.UseNpgsql(connectionString);
        
        return new TenantStoreDbContext(optionsBuilder.Options);
    }
}
