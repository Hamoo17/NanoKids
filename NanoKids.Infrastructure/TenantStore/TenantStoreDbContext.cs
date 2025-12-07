using Finbuckle.MultiTenant.EntityFrameworkCore.Stores;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Models;
using NanoKids.Infrastructure.Identity;

namespace NanoKids.Infrastructure.TenantStore;

/// <summary>
/// Central database context for storing all tenant information and master Identity.
/// Combines Finbuckle's tenant store with ASP.NET Core Identity for SuperAdmin/CustomerServices users.
/// </summary>
public class TenantStoreDbContext : IdentityDbContext<MasterUser, MasterRole, Guid>
{
    public TenantStoreDbContext(DbContextOptions<TenantStoreDbContext> options) 
        : base(options) 
    { 
    }

    public DbSet<AppTenantInfo> Tenants => Set<AppTenantInfo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure tenant entity (similar to EFCoreStoreDbContext)
        modelBuilder.Entity<AppTenantInfo>(entity =>
        {
            entity.ToTable("Tenants");
            
            entity.HasKey(t => t.Id);
            
            entity.Property(t => t.Id)
                .HasMaxLength(64);
            
            entity.Property(t => t.Identifier)
                .HasMaxLength(64)
                .IsRequired();
            
            entity.HasIndex(t => t.Identifier)
                .IsUnique();
            
            entity.Property(t => t.Name)
                .HasMaxLength(256);
            
            entity.Property(t => t.ConnectionString)
                .HasMaxLength(1024);
            
            entity.Property(t => t.ParentId)
                .HasMaxLength(64);
            
            entity.Property(t => t.AdminEmail)
                .HasMaxLength(256);
            
            entity.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
        });

        // Customize Identity table names with "Master" prefix
        modelBuilder.Entity<MasterUser>(entity =>
        {
            entity.ToTable("MasterUsers");
        });

        modelBuilder.Entity<MasterRole>(entity =>
        {
            entity.ToTable("MasterRoles");
        });

        modelBuilder.Entity<IdentityUserRole<Guid>>(entity =>
        {
            entity.ToTable("MasterUserRoles");
        });

        modelBuilder.Entity<IdentityUserClaim<Guid>>(entity =>
        {
            entity.ToTable("MasterUserClaims");
        });

        modelBuilder.Entity<IdentityUserLogin<Guid>>(entity =>
        {
            entity.ToTable("MasterUserLogins");
        });

        modelBuilder.Entity<IdentityRoleClaim<Guid>>(entity =>
        {
            entity.ToTable("MasterRoleClaims");
        });

        modelBuilder.Entity<IdentityUserToken<Guid>>(entity =>
        {
            entity.ToTable("MasterUserTokens");
        });
    }
}
