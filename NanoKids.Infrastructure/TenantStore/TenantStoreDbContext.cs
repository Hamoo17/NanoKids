using Finbuckle.MultiTenant.EntityFrameworkCore.Stores;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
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

    // Tenant Management
    public DbSet<AppTenantInfo> Tenants => Set<AppTenantInfo>();
    
    // Subscription & Billing
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    
    // Landing Page Content
    public DbSet<LandingHero> LandingHeroes => Set<LandingHero>();
    public DbSet<LandingFeature> LandingFeatures => Set<LandingFeature>();
    public DbSet<LandingTestimonial> LandingTestimonials => Set<LandingTestimonial>();
    public DbSet<LandingFaq> LandingFaqs => Set<LandingFaq>();
    public DbSet<LandingStatistic> LandingStatistics => Set<LandingStatistic>();
    public DbSet<LandingCta> LandingCtas => Set<LandingCta>();
    public DbSet<LandingSeo> LandingSeo => Set<LandingSeo>();
    
    // Refresh Tokens (Master Users)
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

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

        // Configure Plan entity
        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).HasMaxLength(128).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(512).IsRequired();
            entity.Property(p => p.Currency).HasMaxLength(3).HasDefaultValue("USD");
            entity.Property(p => p.RegularPrice).HasColumnType("decimal(18,2)");
            entity.Property(p => p.SalePrice).HasColumnType("decimal(18,2)");
            entity.HasIndex(p => p.DisplayOrder);
        });

        // Configure Subscription entity
        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.TenantId).HasMaxLength(64).IsRequired();
            entity.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(s => s.TenantId);
            entity.HasIndex(s => new { s.TenantId, s.Status });
            
            entity.HasOne(s => s.Plan)
                .WithMany(p => p.Subscriptions)
                .HasForeignKey(s => s.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Invoice entity
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.InvoiceNumber).HasMaxLength(50).IsRequired();
            entity.Property(i => i.TenantId).HasMaxLength(64).IsRequired();
            entity.Property(i => i.Currency).HasMaxLength(3).HasDefaultValue("USD");
            entity.Property(i => i.Subtotal).HasColumnType("decimal(18,2)");
            entity.Property(i => i.Discount).HasColumnType("decimal(18,2)");
            entity.Property(i => i.Tax).HasColumnType("decimal(18,2)");
            entity.Property(i => i.Total).HasColumnType("decimal(18,2)");
            entity.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(i => i.PaymentMethod).HasConversion<string>().HasMaxLength(20);
            entity.Property(i => i.BillingName).HasMaxLength(256).IsRequired();
            entity.Property(i => i.BillingEmail).HasMaxLength(256).IsRequired();
            entity.HasIndex(i => i.InvoiceNumber).IsUnique();
            entity.HasIndex(i => new { i.TenantId, i.Status });
            
            entity.HasOne(i => i.Subscription)
                .WithMany(s => s.Invoices)
                .HasForeignKey(i => i.SubscriptionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure InvoiceItem entity
        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(ii => ii.Id);
            entity.Property(ii => ii.Description).HasMaxLength(512).IsRequired();
            entity.Property(ii => ii.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(ii => ii.Discount).HasColumnType("decimal(18,2)");
            entity.Property(ii => ii.Total).HasColumnType("decimal(18,2)");
            
            entity.HasOne(ii => ii.Invoice)
                .WithMany(i => i.Items)
                .HasForeignKey(ii => ii.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Payment entity
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            entity.Property(p => p.Currency).HasMaxLength(3).HasDefaultValue("USD");
            entity.Property(p => p.PaymentMethod).HasConversion<string>().HasMaxLength(20);
            entity.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(p => p.TransactionId).HasMaxLength(256);
            entity.HasIndex(p => p.TransactionId);
            
            entity.HasOne(p => p.Invoice)
                .WithMany(i => i.Payments)
                .HasForeignKey(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Landing Page entities
        modelBuilder.Entity<LandingHero>(entity =>
        {
            entity.HasKey(h => h.Id);
            entity.Property(h => h.Heading).HasMaxLength(256).IsRequired();
            entity.Property(h => h.Subheading).HasMaxLength(512).IsRequired();
            entity.Property(h => h.PrimaryButtonText).HasMaxLength(50).IsRequired();
            entity.Property(h => h.PrimaryButtonLink).HasMaxLength(512).IsRequired();
        });

        modelBuilder.Entity<LandingFeature>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Title).HasMaxLength(128).IsRequired();
            entity.Property(f => f.Description).HasMaxLength(512).IsRequired();
            entity.HasIndex(f => f.DisplayOrder);
        });

        modelBuilder.Entity<LandingTestimonial>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.CustomerName).HasMaxLength(128).IsRequired();
            entity.Property(t => t.Content).HasMaxLength(1000).IsRequired();
            entity.HasIndex(t => t.DisplayOrder);
        });

        modelBuilder.Entity<LandingFaq>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Question).HasMaxLength(512).IsRequired();
            entity.Property(f => f.Answer).HasMaxLength(2000).IsRequired();
            entity.HasIndex(f => f.DisplayOrder);
        });

        modelBuilder.Entity<LandingStatistic>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Label).HasMaxLength(128).IsRequired();
            entity.Property(s => s.Value).HasMaxLength(50).IsRequired();
            entity.HasIndex(s => s.DisplayOrder);
        });

        modelBuilder.Entity<LandingCta>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Heading).HasMaxLength(256).IsRequired();
            entity.Property(c => c.ButtonText).HasMaxLength(50).IsRequired();
            entity.Property(c => c.ButtonLink).HasMaxLength(512).IsRequired();
            entity.Property(c => c.Section).HasMaxLength(50).HasDefaultValue("default");
        });

        modelBuilder.Entity<LandingSeo>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.PageTitle).HasMaxLength(256).IsRequired();
            entity.Property(s => s.MetaDescription).HasMaxLength(512).IsRequired();
        });
    }
}
