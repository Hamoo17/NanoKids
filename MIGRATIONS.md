# Database Migrations Guide

This document provides comprehensive instructions for managing Entity Framework Core migrations in the NanoKids multi-tenant SaaS platform.

## Table of Contents

- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Master Database Migrations (TenantStoreDbContext)](#master-database-migrations-tenantstoredbcontext)
- [Per-Tenant Database Migrations (ApplicationDbContext)](#per-tenant-database-migrations-applicationdbcontext)
- [Migration Best Practices](#migration-best-practices)
- [Common Issues and Solutions](#common-issues-and-solutions)

---

## Overview

NanoKids uses **two separate database contexts**:

1. **TenantStoreDbContext** (Master Database)
   - Stores all tenant information, connection strings, and master identity (SuperAdmin, CustomerServices)
   - Located in: `NanoKids.Infrastructure/TenantStore/TenantStoreDbContext.cs`
   - One database for the entire SaaS platform

2. **ApplicationDbContext** (Per-Tenant Database)
   - Stores tenant-specific data (branches, students, staff, classes)
   - Per-tenant identity (TenantAdmin, BranchManager, Staff)
   - Located in: `NanoKids.Infrastructure/Persistence/ApplicationDbContext.cs`
   - Separate database per tenant (connection string stored in master DB)

---

## Prerequisites

### Required Tools

```powershell
# Install EF Core CLI tools globally (if not already installed)
dotnet tool install --global dotnet-ef

# Or update to latest version
dotnet tool update --global dotnet-ef

# Verify installation
dotnet ef --version
```

### Project Structure

Migrations are **stored in the Infrastructure project** but **executed via the API project** (which has the startup configuration):

```
NanoKids.slnx
├── NanoKids/                      (API project - startup project)
├── NanoKids.Core/                 (Domain entities)
├── NanoKids.Application/          (Business logic)
└── NanoKids.Infrastructure/       (Data access - migrations stored here)
    ├── Persistence/
    │   └── ApplicationDbContext.cs
    └── TenantStore/
        └── TenantStoreDbContext.cs
```

---

## Master Database Migrations (TenantStoreDbContext)

### Connection String Configuration

Ensure your `appsettings.json` or `appsettings.Development.json` contains:

```json
{
  "ConnectionStrings": {
    "TenantStore": "Host=localhost;Port=5432;Database=nanokids_master;Username=postgres;Password=your_password"
  }
}
```

### Creating a New Migration

```powershell
# Navigate to solution root
cd C:\Users\ahmed\source\repos\NanoKids

# Create migration
dotnet ef migrations add <MigrationName> `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context TenantStoreDbContext `
  --output-dir TenantStore/Migrations

# Example: Adding subscription plans table
dotnet ef migrations add AddSubscriptionPlans `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context TenantStoreDbContext `
  --output-dir TenantStore/Migrations
```

### Applying Migrations

```powershell
# Apply all pending migrations to master database
dotnet ef database update `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context TenantStoreDbContext

# Apply to specific migration (rollback or forward)
dotnet ef database update <MigrationName> `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context TenantStoreDbContext
```

### Viewing Migration History

```powershell
# List all migrations
dotnet ef migrations list `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context TenantStoreDbContext

# View migration SQL without applying
dotnet ef migrations script `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context TenantStoreDbContext `
  --output migration.sql
```

### Removing Last Migration (if not applied)

```powershell
dotnet ef migrations remove `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context TenantStoreDbContext
```

---

## Per-Tenant Database Migrations (ApplicationDbContext)

### Connection String Configuration

**Important:** ApplicationDbContext is multi-tenant and uses **tenant-specific connection strings** resolved at runtime. For migrations, you need to provide a connection string via environment variable or command-line.

#### Option 1: Using appsettings.json (Development)

Add a default tenant connection string for development:

```json
{
  "ConnectionStrings": {
    "TenantStore": "Host=localhost;Port=5432;Database=nanokids_master;Username=postgres;Password=your_password",
    "DefaultTenant": "Host=localhost;Port=5432;Database=nanokids_tenant_demo;Username=postgres;Password=your_password"
  }
}
```

Update `ApplicationDbContext.OnConfiguring` to support design-time:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        var connectionString = _tenantAccessor?.MultiTenantContext?.TenantInfo?.ConnectionString;
        
        // Fallback for design-time (migrations)
        if (string.IsNullOrEmpty(connectionString))
        {
            connectionString = Environment.GetEnvironmentVariable("TENANT_CONNECTION_STRING")
                ?? "Host=localhost;Port=5432;Database=nanokids_tenant_default;Username=postgres;Password=your_password";
        }

        if (!string.IsNullOrEmpty(connectionString))
        {
            optionsBuilder.UseNpgsql(connectionString);
        }
    }

    base.OnConfiguring(optionsBuilder);
}
```

#### Option 2: Using Environment Variable

```powershell
# Set environment variable for current session
$env:TENANT_CONNECTION_STRING="Host=localhost;Port=5432;Database=nanokids_tenant_demo;Username=postgres;Password=your_password"
```

### Creating a New Migration

```powershell
# Navigate to solution root
cd C:\Users\ahmed\source\repos\NanoKids

# Create migration
dotnet ef migrations add <MigrationName> `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context ApplicationDbContext `
  --output-dir Persistence/Migrations

# Example: Adding attendance tracking
dotnet ef migrations add AddAttendanceTracking `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context ApplicationDbContext `
  --output-dir Persistence/Migrations
```

### Applying Migrations

#### Manual Update (Development/Testing)

```powershell
# Apply to specific tenant database
$env:TENANT_CONNECTION_STRING="Host=localhost;Port=5432;Database=nanokids_tenant_demo;Username=postgres;Password=your_password"

dotnet ef database update `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context ApplicationDbContext
```

#### Automatic Update (Production)

**The NanoKids platform automatically applies migrations on startup** via `TenantDatabaseMigrator` hosted service:

```csharp
// In NanoKids.Infrastructure/Services/TenantDatabaseMigrator.cs
public class TenantDatabaseMigrator : IHostedService
{
    // Automatically migrates all tenant databases on application startup
}
```

To **disable automatic migrations** in production, comment out this line in `Program.cs`:

```csharp
// builder.Services.AddHostedService<TenantDatabaseMigrator>();
```

### Viewing Migration History

```powershell
# List all migrations
dotnet ef migrations list `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context ApplicationDbContext

# Generate SQL script for review
dotnet ef migrations script `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context ApplicationDbContext `
  --output tenant-migration.sql
```

### Removing Last Migration (if not applied)

```powershell
dotnet ef migrations remove `
  --project NanoKids.Infrastructure `
  --startup-project NanoKids `
  --context ApplicationDbContext
```

---

## Migration Best Practices

### 1. Naming Conventions

Use **descriptive, action-oriented names** with PascalCase:

✅ **Good:**
- `AddStudentAttendanceTable`
- `UpdateClassCapacityColumn`
- `CreateStudentEnrollmentIndex`
- `RemoveDeprecatedStaffRole`

❌ **Bad:**
- `Migration1`
- `UpdateDB`
- `Changes`

### 2. Testing Migrations

Always test migrations in a **non-production environment first**:

```powershell
# 1. Create migration
dotnet ef migrations add TestMigration --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext

# 2. Review generated code in Migrations folder
# 3. Apply to test database
dotnet ef database update --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext

# 4. Test application functionality
# 5. If issues, rollback
dotnet ef database update <PreviousMigration> --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext

# 6. Remove bad migration
dotnet ef migrations remove --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext
```

### 3. Data Migrations

For **data transformations**, use `migrationBuilder.Sql()`:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    // Schema change
    migrationBuilder.AddColumn<string>(
        name: "Status",
        table: "Students",
        maxLength: 20,
        nullable: false,
        defaultValue: "Active");

    // Data migration
    migrationBuilder.Sql(@"
        UPDATE ""Students""
        SET ""Status"" = 'Inactive'
        WHERE ""IsActive"" = false;
    ");
}
```

### 4. Backward Compatibility

For **zero-downtime deployments**, make migrations backward-compatible:

```csharp
// ✅ Phase 1: Add new column (nullable)
migrationBuilder.AddColumn<string>("NewColumn", "Students", nullable: true);

// ✅ Phase 2 (separate migration): Populate data
migrationBuilder.Sql("UPDATE Students SET NewColumn = OldColumn");

// ✅ Phase 3 (separate migration): Make non-nullable
migrationBuilder.AlterColumn<string>("NewColumn", "Students", nullable: false);

// ✅ Phase 4 (separate migration): Remove old column
migrationBuilder.DropColumn("OldColumn", "Students");
```

### 5. Index Management

Always add indexes for **foreign keys and frequently queried columns**:

```csharp
migrationBuilder.CreateIndex(
    name: "IX_Students_BranchId_IsActive",
    table: "Students",
    columns: new[] { "BranchId", "IsActive" });
```

### 6. Migration Rollback Strategy

Test rollback scenarios:

```powershell
# Apply migration
dotnet ef database update NewMigration --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext

# Rollback
dotnet ef database update PreviousMigration --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext
```

---

## Common Issues and Solutions

### Issue 1: "Build failed" during migration

**Error:**
```
Build failed. Use dotnet build to see the errors.
```

**Solution:**
```powershell
# Build the solution first
dotnet build NanoKids.slnx

# Then create migration
dotnet ef migrations add <Name> --project NanoKids.Infrastructure --startup-project NanoKids --context <ContextName>
```

### Issue 2: "No database provider configured"

**Error:**
```
No database provider has been configured for this DbContext
```

**Solution:**
Ensure connection string is set:
- For TenantStoreDbContext: Check `appsettings.json` → `ConnectionStrings:TenantStore`
- For ApplicationDbContext: Set `TENANT_CONNECTION_STRING` environment variable

### Issue 3: "Unable to resolve service for type 'IMultiTenantContextAccessor'"

**Error:**
```
Unable to create an object of type 'ApplicationDbContext'
```

**Solution:**
ApplicationDbContext requires tenant context. Use environment variable or update `OnConfiguring` with fallback.

### Issue 4: "Migrations out of sync" across tenant databases

**Problem:** Some tenants have old migrations applied, others have new ones.

**Solution:**
1. Check applied migrations:
```csharp
var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();
```

2. The `TenantDatabaseMigrator` service handles this automatically on startup.

3. For manual fix, run update for each tenant:
```powershell
# Loop through tenant connection strings and apply
foreach ($tenant in $tenants) {
    $env:TENANT_CONNECTION_STRING = $tenant.ConnectionString
    dotnet ef database update --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext
}
```

### Issue 5: "Cannot drop table because it is referenced by a foreign key"

**Error during migration rollback:**
```
Could not drop object 'Students' because it is referenced by a FOREIGN KEY constraint
```

**Solution:**
Ensure `Down()` method drops constraints first:

```csharp
protected override void Down(MigrationBuilder migrationBuilder)
{
    // Drop foreign keys first
    migrationBuilder.DropForeignKey("FK_Students_Classes", "Students");
    
    // Then drop table
    migrationBuilder.DropTable("Students");
}
```

### Issue 6: "A second operation started on this context"

**Error in concurrent migrations:**
```
A second operation started on this context before a previous operation completed
```

**Solution:**
Disable automatic migrations temporarily:
```csharp
// In Program.cs, comment out:
// builder.Services.AddHostedService<TenantDatabaseMigrator>();
```

---

## Quick Reference Commands

### Master Database (TenantStoreDbContext)

```powershell
# Create migration
dotnet ef migrations add <Name> --project NanoKids.Infrastructure --startup-project NanoKids --context TenantStoreDbContext --output-dir TenantStore/Migrations

# Apply
dotnet ef database update --project NanoKids.Infrastructure --startup-project NanoKids --context TenantStoreDbContext

# List
dotnet ef migrations list --project NanoKids.Infrastructure --startup-project NanoKids --context TenantStoreDbContext

# Remove
dotnet ef migrations remove --project NanoKids.Infrastructure --startup-project NanoKids --context TenantStoreDbContext
```

### Per-Tenant Database (ApplicationDbContext)

```powershell
# Set connection string
$env:TENANT_CONNECTION_STRING="Host=localhost;Port=5432;Database=nanokids_tenant_demo;Username=postgres;Password=your_password"

# Create migration
dotnet ef migrations add <Name> --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext --output-dir Persistence/Migrations

# Apply
dotnet ef database update --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext

# List
dotnet ef migrations list --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext

# Remove
dotnet ef migrations remove --project NanoKids.Infrastructure --startup-project NanoKids --context ApplicationDbContext
```

---

## Additional Resources

- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Migrations Overview](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [Multi-Tenant Migrations](https://www.finbuckle.com/MultiTenant/Docs/v6.12.0/EFCore)

---

**Last Updated:** December 7, 2025  
**Version:** 1.0  
**Maintained by:** NanoKids Development Team
