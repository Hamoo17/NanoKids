using Finbuckle.MultiTenant.Abstractions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Models;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.Services;

namespace NanoKids.Infrastructure.Persistence;

/// <summary>
/// Per-tenant database context with Identity support and branch-level query filters.
/// Connection string is resolved at request time from the current tenant.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    private readonly IMultiTenantContextAccessor<AppTenantInfo>? _tenantAccessor;
    private readonly CurrentBranchService? _currentBranch;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IMultiTenantContextAccessor<AppTenantInfo> tenantAccessor,
        CurrentBranchService currentBranch)
        : base(options)
    {
        _tenantAccessor = tenantAccessor;
        _currentBranch = currentBranch;
    }

    // Domain entities
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<TenantSettings> TenantSettings => Set<TenantSettings>();
    
    // Student-related entities
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<StudentAssessment> StudentAssessments => Set<StudentAssessment>();
    public DbSet<StudentAssessmentDetail> StudentAssessmentDetails => Set<StudentAssessmentDetail>();
    public DbSet<StudentDailyTracking> StudentDailyTrackings => Set<StudentDailyTracking>();
    public DbSet<StudentAttendance> StudentAttendances => Set<StudentAttendance>();
    public DbSet<StudentSubscription> StudentSubscriptions => Set<StudentSubscription>();
    public DbSet<StudentPayment> StudentPayments => Set<StudentPayment>();
    
    // Assessment entities
    public DbSet<AssessmentType> AssessmentTypes => Set<AssessmentType>();
    public DbSet<AssessmentIndicator> AssessmentIndicators => Set<AssessmentIndicator>();
    
    // Payment entities
    public DbSet<PaymentPlan> PaymentPlans => Set<PaymentPlan>();
    
    // Organization entities
    public DbSet<Level> Levels => Set<Level>();
    public DbSet<Role> StaffRoles => Set<Role>();
    
    // Staff entities
    public DbSet<StaffAttendance> StaffAttendances => Set<StaffAttendance>();
    public DbSet<StaffRewardsPenalties> StaffRewardsPenalties => Set<StaffRewardsPenalties>();
    
    // Transport entities
    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<Driver> Drivers => Set<Driver>();
    
    // Refresh Tokens (Tenant Users)
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = _tenantAccessor?.MultiTenantContext?.TenantInfo?.ConnectionString;
            if (!string.IsNullOrEmpty(connectionString))
            {
                optionsBuilder.UseNpgsql(connectionString);
            }
        }

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply global query filters for all BranchScopedEntity types
        ApplyBranchScopedQueryFilters(builder);

        // Configure Identity table names
        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<ApplicationRole>().ToTable("Roles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<Guid>>().ToTable("UserTokens");

        // Branch entity
        builder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(512);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Student entity
        builder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).HasMaxLength(128).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(128).IsRequired();
            entity.Property(e => e.Period).HasMaxLength(128);
            entity.Property(e => e.Address).HasMaxLength(512);
            entity.Property(e => e.Gender).HasConversion<string>().HasMaxLength(10);

            entity.HasOne(e => e.Branch)
                .WithMany(b => b.Students)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.Parent)
                .WithMany(p => p.Students)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Staff entity
        builder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).HasMaxLength(128).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(128).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.DeviceUserID).HasMaxLength(128);
            entity.Property(e => e.BaseSalary).HasPrecision(10, 2);

            entity.HasOne(e => e.Branch)
                .WithMany(b => b.Staff)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(e => e.Role)
                .WithMany(r => r.StaffMembers)
                .HasForeignKey(e => e.RoleID)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Class entity
        builder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(128).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(512);
            entity.Property(e => e.AgeGroup).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(e => e.Branch)
                .WithMany(b => b.Classes)
                .HasForeignKey(e => e.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Teacher)
                .WithMany(s => s.Classes)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // TenantSettings entity (single row per tenant)
        builder.Entity<TenantSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PlanId).HasMaxLength(64).IsRequired();
            entity.Property(e => e.BillingStatus).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.MonthlyPrice).HasPrecision(10, 2);
        });

        // ApplicationUser extensions
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FirstName).HasMaxLength(128);
            entity.Property(e => e.LastName).HasMaxLength(128);
        });
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Applies global query filters for all entities inheriting from BranchScopedEntity.
    /// Filters by soft delete (IsDeleted) and current branch context.
    /// Supports single branch or multiple branches filtering.
    /// </summary>
    private void ApplyBranchScopedQueryFilters(ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(BranchScopedEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                
                // !e.IsDeleted
                var isNotDeletedProperty = System.Linq.Expressions.Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var isNotDeleted = System.Linq.Expressions.Expression.Not(isNotDeletedProperty);
                
                // e.BranchId
                var branchIdProperty = System.Linq.Expressions.Expression.Property(parameter, nameof(BranchScopedEntity.BranchId));
                
                // _currentBranch.BranchId
                var currentBranchField = System.Linq.Expressions.Expression.Field(
                    System.Linq.Expressions.Expression.Constant(this), 
                    "_currentBranch");
                var currentBranchIdProperty = System.Linq.Expressions.Expression.Property(
                    currentBranchField, 
                    nameof(CurrentBranchService.BranchId));
                
                // _currentBranch.BranchIds
                var currentBranchIdsProperty = System.Linq.Expressions.Expression.Property(
                    currentBranchField, 
                    nameof(CurrentBranchService.BranchIds));
                
                // _currentBranch == null
                var currentBranchIsNull = System.Linq.Expressions.Expression.Equal(
                    currentBranchField,
                    System.Linq.Expressions.Expression.Constant(null, typeof(CurrentBranchService)));
                
                // _currentBranch.BranchId == null
                var currentBranchIdIsNull = System.Linq.Expressions.Expression.Equal(
                    currentBranchIdProperty,
                    System.Linq.Expressions.Expression.Constant(null, typeof(Guid?)));
                
                // Convert e.BranchId (Guid) to nullable for comparison
                var branchIdNullable = System.Linq.Expressions.Expression.Convert(branchIdProperty, typeof(Guid?));
                
                // e.BranchId == _currentBranch.BranchId (single branch match)
                var branchIdMatches = System.Linq.Expressions.Expression.Equal(
                    branchIdNullable,
                    currentBranchIdProperty);
                
                // _currentBranch.BranchIds != null && _currentBranch.BranchIds.Contains(e.BranchId) (multi-branch match)
                var branchIdsNotNull = System.Linq.Expressions.Expression.NotEqual(
                    currentBranchIdsProperty,
                    System.Linq.Expressions.Expression.Constant(null, typeof(List<Guid>)));
                
                var containsMethod = typeof(List<Guid>).GetMethod("Contains", new[] { typeof(Guid) })!;
                var branchIdsContains = System.Linq.Expressions.Expression.Call(
                    currentBranchIdsProperty,
                    containsMethod,
                    branchIdProperty);
                
                var multiBranchMatch = System.Linq.Expressions.Expression.AndAlso(
                    branchIdsNotNull,
                    branchIdsContains);
                
                // Single branch match OR multi-branch match
                var anyBranchMatch = System.Linq.Expressions.Expression.OrElse(branchIdMatches, multiBranchMatch);
                
                // Final: _currentBranch == null || _currentBranch.BranchId == null || (single match) || (multi match)
                var branchFilter = System.Linq.Expressions.Expression.OrElse(
                    currentBranchIsNull,
                    System.Linq.Expressions.Expression.OrElse(currentBranchIdIsNull, anyBranchMatch));
                
                // Final filter: !e.IsDeleted && branchFilter
                var combinedFilter = System.Linq.Expressions.Expression.AndAlso(isNotDeleted, branchFilter);
                
                var lambda = System.Linq.Expressions.Expression.Lambda(combinedFilter, parameter);
                builder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
