using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NanoKids.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for ApplicationDbContext.
/// Used by EF Core tools for migrations when no runtime tenant context is available.
/// </summary>
public class ApplicationDbContextDesignTimeFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        
        // Use a placeholder connection string for design-time migrations
        // This database won't actually be used - migrations are applied at runtime to tenant-specific databases
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=NanoKids_DesignTime;Username=postgres;Password=spostgres");

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
