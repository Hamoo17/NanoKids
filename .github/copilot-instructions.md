# NanoKids AI Coding Instructions

## Business Domain

NanoKids is a **multi-tenant SaaS platform for kindergartens and nurseries**. Each tenant (customer) can operate multiple branches. Core entities: Tenants, Branches, Students, Staff, Classes, Subscriptions.

**User roles**: Super Admin (SaaS owner), Tenant Admin (kindergarten owner), Branch Manager, Staff/Teachers

## Architecture Overview

**.NET 10 multi-tenant Web API** using Clean Architecture:

```
NanoKids.Api        → Controllers, middleware, Program.cs
NanoKids.Application → Business logic, use cases (references Core + Infrastructure)
NanoKids.Core       → Domain models, abstractions (NO dependencies)
NanoKids.Infrastructure → EF Core, tenant store, Identity (references Core)
```

**Dependency flow**: Api → Application → Infrastructure → Core

## Multi-Tenancy Model (Finbuckle.MultiTenant v10)

### Two-Level Isolation
1. **Tenant level**: Separate database per tenant (connection string in EF store)
2. **Branch level**: Shared tenant DB with `BranchId` column + EF global query filters

### Tenant Resolution (in order)
```csharp
// Program.cs configuration
builder.Services.AddMultiTenant<AppTenantInfo>()
    .WithHostStrategy("__tenant__.myapp.com")     // Primary: subdomain (customer1.myapp.com)
    .WithHeaderStrategy("X-Tenant")               // Fallback: header
    .WithClaimStrategy("tenant_id")               // Fallback: JWT claim
    .WithEFCoreStore<TenantStoreDbContext, AppTenantInfo>();

app.UseMultiTenant();  // Must be before UseAuthorization
```

### Key Types
- `AppTenantInfo` (`NanoKids.Core/Models/`) — extends `ITenantInfo` with `ConnectionString`, `ParentId`
- `TenantStoreDbContext` (`NanoKids.Infrastructure/TenantStore/`) — central store for all tenants
- `ApplicationDbContext` — per-tenant context, configured at request time with tenant's connection string

### Per-Tenant DbContext Pattern
```csharp
public class ApplicationDbContext : DbContext
{
    private readonly AppTenantInfo? _tenantInfo;
    
    public ApplicationDbContext(IMultiTenantContextAccessor<AppTenantInfo> accessor)
    {
        _tenantInfo = accessor.MultiTenantContext?.TenantInfo;
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (_tenantInfo?.ConnectionString is not null)
            options.UseSqlServer(_tenantInfo.ConnectionString);
    }
}
```

### Context Services

Three scoped services track the current request context, populated by `CurrentContextMiddleware`:

```csharp
// CurrentUserService - tracks authenticated user
public class CurrentUserService
{
    public Guid? UserId { get; set; }
    public string? Email { get; set; }
    public string? FullName { get; set; }
    public List<string> Roles { get; set; }
    public bool IsAuthenticated { get; }
    public bool IsMasterUser { get; }  // SuperAdmin or CustomerServices
    public bool IsTenantUser { get; }  // TenantAdmin, BranchManager, Staff
}

// CurrentTenantService - wraps IMultiTenantContextAccessor
public class CurrentTenantService
{
    public string? TenantId { get; }
    public string? TenantIdentifier { get; }
    public string? TenantName { get; }
    public bool HasTenant { get; }
}

// CurrentBranchService - for branch-level filtering
public class CurrentBranchService
{
    public Guid? BranchId { get; set; }
    public bool HasAllBranchAccess { get; }
}

// Usage in controllers/services
public class MyService
{
    private readonly CurrentUserService _currentUser;
    
    public async Task<Student> GetStudent(Guid id)
    {
        // Context is automatically populated from JWT claims and headers
        var student = await _db.Students.FindAsync(id);
        
        // Check permissions using context
        if (_currentUser.IsTenantUser && student.BranchId != _currentBranch.BranchId)
            throw new UnauthorizedAccessException();
    }
}

// In DbContext.OnModelCreating - apply global filter
modelBuilder.Entity<Student>()
    .HasQueryFilter(s => s.BranchId == _currentBranch.BranchId);
```

## Identity Architecture

### Master Database Identity (SuperAdmin/CustomerServices)
The central `TenantStoreDbContext` includes ASP.NET Core Identity for SaaS platform administrators:
```csharp
public class TenantStoreDbContext : IdentityDbContext<MasterUser, MasterRole, Guid>
```

**Master Roles**:
- `SuperAdmin` — Full system access, manage tenants, subscriptions, and settings
- `CustomerServices` — Customer support, view tenants and assist with issues

**Default Admin**: `admin@nanokids.com` / `Admin@123` (seeded automatically)

### Per-Tenant Identity (TenantAdmin/Staff)
Each tenant database has its own isolated Identity:
```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
```
- Users, roles, and claims are isolated per tenant
- Roles: TenantAdmin, BranchManager, Staff/Teachers

## Database Architecture

### Master Database (TenantStoreDbContext)
- `Tenants` — all tenant records with connection strings
- `MasterUsers`, `MasterRoles` — Identity for SuperAdmin/CustomerServices
- `Plans` — subscription plans (student limits, pricing)
- `Subscriptions`, `BillingRecords`

### Per-Tenant Database (ApplicationDbContext)
- `Branches`, `Students`, `Staff`, `Classes`
- `TenantSettings` (plan info, limits, renewal date)
- ASP.NET Identity tables (users/roles scoped to tenant)

### Auto-Migration on Startup
```csharp
// MasterDatabaseSeeder - migrates and seeds master DB with roles + admin
// TenantDatabaseMigrator - migrates all tenant databases
```

### EF Core Commands
```powershell
# Master database migrations (central DB with Identity)
dotnet ef migrations add <Name> --project NanoKids.Infrastructure --context TenantStoreDbContext

# Per-tenant migrations (run against tenant DB)
dotnet ef migrations add <Name> --project NanoKids.Infrastructure --context ApplicationDbContext
```

## Subscription Enforcement (Dual-Layer)

Tenant subscriptions enforce limits on both **students** and **branches**. Limits are stored in `TenantSettings`:
- `StudentLimit`: Maximum active students (default varies by plan)
- `BranchLimit`: Maximum branches (default: 1, upgradeable with higher plans)

### API Level (Application layer validation)
```csharp
// Student limit enforcement
public class AddStudentCommandHandler
{
    public async Task Handle(AddStudentCommand cmd)
    {
        var settings = await _settingsRepository.GetSettingsAsync();
        var activeCount = await _studentRepository.GetActiveCountAsync();
        if (activeCount >= settings.StudentLimit)
            return Result.Fail("Student limit reached for current plan");
    }
}

// Branch limit enforcement
public class CreateBranchCommandHandler
{
    public async Task Handle(CreateBranchCommand cmd)
    {
        var settings = await _settingsRepository.GetSettingsAsync();
        if (settings.BranchLimit > 0)
        {
            var currentCount = await _branchRepository.GetActiveBranchCountAsync();
            if (currentCount >= settings.BranchLimit)
                return Result.Fail($"Branch limit reached. Your plan allows {settings.BranchLimit} branch(es).");
        }
    }
}
```

### Database Level (Check constraint)
```sql
-- Applied via EF migration
ALTER TABLE Students ADD CONSTRAINT CK_Students_ActiveLimit 
CHECK (dbo.fn_CheckStudentLimit(BranchId) = 1);
```

## API Response Pattern

All endpoints return a consistent `Result<T>` wrapper for Swagger documentation:
```csharp
public record Result<T>(bool Success, T? Data, string? Error, List<string>? ValidationErrors);

// Controller usage
[ProducesResponseType(typeof(Result<StudentDto>), 200)]
[ProducesResponseType(typeof(Result<object>), 400)]
public async Task<ActionResult<Result<StudentDto>>> GetStudent(Guid id)
```

## Code Conventions

- **Nullable reference types**: Enabled (`<Nullable>enable</Nullable>`)
- **Implicit usings**: Enabled — avoid redundant `using` statements
- **Controllers**: `[ApiController]`, route `[Route("api/[controller]")]`
- **DTOs**: Use records for immutability
- **Validation**: FluentValidation in Application layer

## Build & Run

```powershell
dotnet build NanoKids.slnx
dotnet run --project NanoKids/NanoKids.Api.csproj

# Endpoints: http://localhost:5072 | https://localhost:7183
# OpenAPI: /openapi/v1.json (dev only)
```

## Key Files

| Purpose | Location |
|---------|----------|
| Solution | `NanoKids.slnx` |
| API entry | `NanoKids/Program.cs` |
| Tenant model | `NanoKids.Core/Models/AppTenantInfo.cs` |
| Domain entities | `NanoKids.Core/Entities/` (Branch, Student, Staff, Class, TenantSettings) |
| Tenant store | `NanoKids.Infrastructure/TenantStore/TenantStoreDbContext.cs` |
| Per-tenant context | `NanoKids.Infrastructure/Persistence/ApplicationDbContext.cs` |
| Master identity models | `NanoKids.Infrastructure/Identity/MasterIdentity.cs` (MasterUser, MasterRole, MasterRoles) |
| Per-tenant identity | `NanoKids.Infrastructure/Identity/` (ApplicationUser, ApplicationRole) |
| Context services | `NanoKids.Infrastructure/Services/Current*Service.cs` (User, Tenant, Branch) |
| Context middleware | `NanoKids/Middleware/CurrentContextMiddleware.cs` |
| Auto-migration | `NanoKids.Infrastructure/Services/TenantDatabaseMigrator.cs` |
| Master DB seeder | `NanoKids.Infrastructure/Services/MasterDatabaseSeeder.cs` |
| Tenant management | `NanoKids.Infrastructure/Services/TenantManagementService.cs` |
| Tenant DTOs | `NanoKids.Application/Tenants/DTOs/TenantDTOs.cs` |
| Tenant validators | `NanoKids.Application/Tenants/Validators/TenantValidators.cs` |
| Auth DTOs | `NanoKids.Application/Auth/DTOs/AuthDTOs.cs` |
| Auth validators | `NanoKids.Application/Auth/Validators/AuthValidators.cs` |
| Tenant controller | `NanoKids/Controllers/TenantsController.cs` |
| Auth controller | `NanoKids/Controllers/AuthController.cs` |
| Auth policies | `NanoKids/Auth/AuthPolicies.cs` |
| JWT service | `NanoKids/Auth/JwtService.cs` |
| Config | `NanoKids/appsettings.json` |

## Tenant Management API

The `TenantsController` provides full CRUD for tenant lifecycle:

| Endpoint | Method | Description | Policy |
|----------|--------|-------------|--------|
| `/api/tenants` | GET | List all tenants | TenantReadAccess |
| `/api/tenants/{id}` | GET | Get tenant by ID | TenantReadAccess |
| `/api/tenants/by-identifier/{identifier}` | GET | Get tenant by subdomain | TenantReadAccess |
| `/api/tenants/stats` | GET | Global tenant statistics | TenantReadAccess |
| `/api/tenants` | POST | Create new tenant + provision DB | TenantFullAccess |
| `/api/tenants/{id}` | PUT | Update tenant details | TenantFullAccess |
| `/api/tenants/{id}/activate` | POST | Activate suspended tenant | TenantStatusManagement |
| `/api/tenants/{id}/suspend` | POST | Suspend tenant (keep data) | TenantStatusManagement |
| `/api/tenants/{id}/cancel` | POST | Cancel subscription | TenantStatusManagement |
| `/api/tenants/{id}` | DELETE | Permanently delete tenant | TenantDelete |
| `/api/tenants/{id}/provision` | POST | Manually provision tenant database | TenantFullAccess |

## Authentication API

The `AuthController` provides master identity authentication:

| Endpoint | Method | Description | Policy |
|----------|--------|-------------|--------|
| `/api/auth/login` | POST | Login with email/password | Anonymous |
| `/api/auth/me` | GET | Get current user info | Authenticated |
| `/api/auth/users` | GET | List all master users (paginated) | MasterUserManagement |
| `/api/auth/users` | POST | Create new master user | MasterUserManagement |
| `/api/auth/users/{id}/change-password` | POST | Change user password | MasterUserManagement |
| `/api/auth/users/{id}/deactivate` | POST | Deactivate user account | MasterUserManagement |

## Authorization Policies

```csharp
// NanoKids/Auth/AuthPolicies.cs
public static class AuthPolicies
{
    public const string TenantFullAccess = "TenantFullAccess";         // SuperAdmin only
    public const string TenantReadAccess = "TenantReadAccess";         // SuperAdmin, CustomerServices
    public const string TenantStatusManagement = "TenantStatusManagement"; // SuperAdmin only
    public const string TenantDelete = "TenantDelete";                 // SuperAdmin only
    public const string MasterUserManagement = "MasterUserManagement"; // SuperAdmin only
}
```

## JWT Configuration

```json
// appsettings.json
{
  "Jwt": {
    "Secret": "your-secret-key-at-least-32-chars",
    "Issuer": "NanoKids.Api",
    "Audience": "NanoKids.Clients",
    "ExpirationInMinutes": 60
  }
}
```

## Swagger UI Authentication

Swagger UI at `/swagger` supports:
- **Bearer Token**: JWT token in Authorization header
- **X-Tenant Header**: Tenant identifier for multi-tenant context

To authenticate in Swagger:
1. Call `POST /api/auth/login` with `admin@nanokids.com` / `Admin@123`
2. Copy the token from response
3. Click "Authorize" button
4. Enter token (without "Bearer " prefix)
