using Finbuckle.MultiTenant;
using Finbuckle.MultiTenant.Abstractions;
using Finbuckle.MultiTenant.AspNetCore.Extensions;
using Finbuckle.MultiTenant.Extensions;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NanoKids.Api.Auth;
using NanoKids.Api.Middleware;
using NanoKids.Api.Swagger;
using NanoKids.Application.Auth;
using NanoKids.Application.Tenants;
using NanoKids.Core.Models;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.Persistence;
using NanoKids.Infrastructure.Services;
using NanoKids.Infrastructure.TenantStore;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// ===== Database Configuration =====

// Central tenant store database (with Master Identity)
builder.Services.AddDbContext<TenantStoreDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TenantStore")));

// Per-tenant database context (connection string resolved at runtime)
builder.Services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
{
    // Connection string is configured in ApplicationDbContext.OnConfiguring via IMultiTenantContextAccessor
});

// ===== Multi-Tenancy Configuration =====

builder.Services.AddMultiTenant<AppTenantInfo>()
    .WithHostStrategy("__tenant__.*")           // Primary: subdomain (tenant1.myapp.com)
    .WithHostStrategy("__tenant__.api.*")           // Primary: subdomain (tenant1.myapp.com)
    .WithHeaderStrategy("X-Tenant")             // Fallback: header for API clients
    .WithClaimStrategy("tenant_id");            // Fallback: JWT claim

// Register custom tenant store
builder.Services.AddScoped<IMultiTenantStore<AppTenantInfo>, CustomTenantStore>();

// ===== Context Services =====

builder.Services.AddScoped<CurrentBranchService>();
builder.Services.AddScoped<CurrentUserService>();
builder.Services.AddScoped<CurrentTenantService>();

// ===== Master Identity (SuperAdmin, CustomerServices) =====

builder.Services.AddIdentity<MasterUser, MasterRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<TenantStoreDbContext>()
.AddDefaultTokenProviders();

// ===== Tenant Identity (TenantAdmin, BranchManager, Staff, Teacher) =====

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
.AddRoles<ApplicationRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager<SignInManager<ApplicationUser>>()
.AddDefaultTokenProviders();

// ===== JWT Authentication =====

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT:Secret not configured in appsettings.json");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "NanoKids";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "NanoKids";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// ===== Authorization Policies =====

builder.Services.AddAuthorization(options =>
{
    // Full access to tenant management (create, update, delete)
    options.AddPolicy(AuthPolicies.TenantFullAccess, policy =>
        policy.RequireRole(MasterRoles.SuperAdmin));

    // Read-only access to tenant information
    options.AddPolicy(AuthPolicies.TenantReadAccess, policy =>
        policy.RequireRole(MasterRoles.SuperAdmin, MasterRoles.CustomerServices));

    // Modify tenant status (activate, suspend, cancel)
    options.AddPolicy(AuthPolicies.TenantStatusManagement, policy =>
        policy.RequireRole(MasterRoles.SuperAdmin));

    // Delete tenants permanently
    options.AddPolicy(AuthPolicies.TenantDelete, policy =>
        policy.RequireRole(MasterRoles.SuperAdmin));

    // Manage master users
    options.AddPolicy(AuthPolicies.MasterUserManagement, policy =>
        policy.RequireRole(MasterRoles.SuperAdmin));
});

// ===== JWT Service =====

builder.Services.AddScoped<IJwtService, JwtService>();

// ===== Auto-Migration & Seeding Services =====

builder.Services.AddHostedService<MasterDatabaseSeeder>();  // Seeds master DB with roles + admin
builder.Services.AddHostedService<TenantDatabaseMigrator>(); // Migrates tenant DBs

// ===== Application Services =====

builder.Services.AddScoped<ITenantManagementService, TenantManagementService>();
builder.Services.AddScoped<ITenantAuthService, TenantAuthService>();

// Repositories
builder.Services.AddScoped<NanoKids.Core.Interfaces.IClassRepository, NanoKids.Infrastructure.Repositories.ClassRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.IBranchRepository, NanoKids.Infrastructure.Repositories.BranchRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.ITenantSettingsRepository, NanoKids.Infrastructure.Repositories.TenantSettingsRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.IBusRepository, NanoKids.Infrastructure.Repositories.BusRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.IDriverRepository, NanoKids.Infrastructure.Repositories.DriverRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.ILevelRepository, NanoKids.Infrastructure.Repositories.LevelRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.IParentRepository, NanoKids.Infrastructure.Repositories.ParentRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.IStudentRepository, NanoKids.Infrastructure.Repositories.StudentRepository>();
builder.Services.AddScoped<NanoKids.Application.Plans.Queries.IPlanRepository, NanoKids.Infrastructure.Repositories.PlanRepository>();
builder.Services.AddScoped<NanoKids.Application.Plans.Commands.IPlanWriteRepository, NanoKids.Infrastructure.Repositories.PlanRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.IRoleRepository, NanoKids.Infrastructure.Repositories.RoleRepository>();
builder.Services.AddScoped<NanoKids.Core.Interfaces.IStudentDailyTrackingRepository, NanoKids.Infrastructure.Repositories.StudentDailyTrackingRepository>();

// Class management handlers
builder.Services.AddScoped<NanoKids.Application.Classes.Queries.GetClassesQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Classes.Queries.GetClassByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Classes.Commands.CreateClassCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Classes.Commands.UpdateClassCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Classes.Commands.DeleteClassCommandHandler>();

// Level management handlers
builder.Services.AddScoped<NanoKids.Application.Levels.Queries.GetLevelsQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Levels.Queries.GetLevelByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Levels.Commands.CreateLevelCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Levels.Commands.UpdateLevelCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Levels.Commands.DeleteLevelCommandHandler>();

// Bus management handlers
builder.Services.AddScoped<NanoKids.Application.Buses.Queries.GetBusesQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Buses.Queries.GetBusByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Buses.Commands.CreateBusCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Buses.Commands.UpdateBusCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Buses.Commands.DeleteBusCommandHandler>();

// Driver management handlers
builder.Services.AddScoped<NanoKids.Application.Drivers.Queries.GetDriversQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Drivers.Queries.GetDriverByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Drivers.Commands.CreateDriverCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Drivers.Commands.UpdateDriverCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Drivers.Commands.DeleteDriverCommandHandler>();

// Parent management handlers
builder.Services.AddScoped<NanoKids.Application.Parents.Queries.GetParentsQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Parents.Queries.GetParentByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Parents.Commands.CreateParentCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Parents.Commands.UpdateParentCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Parents.Commands.DeleteParentCommandHandler>();

// Student management handlers
builder.Services.AddScoped<NanoKids.Application.Students.Queries.GetStudentsQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Students.Queries.GetStudentByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Students.Commands.CreateStudentCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Students.Commands.UpdateStudentCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Students.Commands.DeleteStudentCommandHandler>();

// Role management handlers
builder.Services.AddScoped<NanoKids.Application.Roles.Queries.GetRolesQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Roles.Queries.GetRoleByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Roles.Commands.CreateRoleCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Roles.Commands.UpdateRoleCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Roles.Commands.DeleteRoleCommandHandler>();

// Staff repository
builder.Services.AddScoped<NanoKids.Core.Interfaces.IStaffRepository, NanoKids.Infrastructure.Repositories.StaffRepository>();

// Staff management handlers
builder.Services.AddScoped<NanoKids.Application.Staff.Queries.GetStaffQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Staff.Queries.GetStaffByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Staff.Commands.CreateStaffCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Staff.Commands.UpdateStaffCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Staff.Commands.DeleteStaffCommandHandler>();

// Branch management handlers
builder.Services.AddScoped<NanoKids.Application.Branches.Queries.GetBranchesQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Branches.Queries.GetBranchByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Branches.Queries.GetUserBranchesQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Branches.Commands.CreateBranchCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Branches.Commands.UpdateBranchCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Branches.Commands.DeleteBranchCommandHandler>();

// Plan management handlers
builder.Services.AddScoped<NanoKids.Application.Plans.Queries.GetPlansQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Plans.Commands.CreatePlanCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Plans.Commands.UpdatePlanCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Plans.Commands.DeletePlanCommandHandler>();

// Subscription repositories and handlers
builder.Services.AddScoped<NanoKids.Application.Subscriptions.Queries.ISubscriptionRepository, NanoKids.Infrastructure.Repositories.SubscriptionRepository>();
builder.Services.AddScoped<NanoKids.Application.Subscriptions.Commands.ISubscriptionWriteRepository, NanoKids.Infrastructure.Repositories.SubscriptionRepository>();
builder.Services.AddScoped<NanoKids.Application.Subscriptions.Queries.GetSubscriptionsQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.Subscriptions.Commands.CreateSubscriptionCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Subscriptions.Commands.UpdateSubscriptionCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.Subscriptions.Commands.CancelSubscriptionCommandHandler>();

// Landing page repository and handler
builder.Services.AddScoped<NanoKids.Application.Landing.Queries.ILandingContentRepository, NanoKids.Infrastructure.Repositories.LandingContentRepository>();
builder.Services.AddScoped<NanoKids.Application.Landing.Queries.GetLandingContentQueryHandler>();

// Student daily tracking handlers
builder.Services.AddScoped<NanoKids.Application.StudentDailyTracking.Queries.GetStudentDailyTrackingsQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentDailyTracking.Queries.GetStudentDailyTrackingByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentDailyTracking.Commands.CreateStudentDailyTrackingCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentDailyTracking.Commands.UpdateStudentDailyTrackingCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentDailyTracking.Commands.DeleteStudentDailyTrackingCommandHandler>();

// Student attendance repository
builder.Services.AddScoped<NanoKids.Core.Interfaces.IStudentAttendanceRepository, NanoKids.Infrastructure.Repositories.StudentAttendanceRepository>();

// Student attendance handlers
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Queries.GetStudentAttendancesQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Queries.GetStudentAttendanceByIdQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Commands.CreateStudentAttendanceCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Commands.UpdateStudentAttendanceCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Commands.DeleteStudentAttendanceCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Commands.BulkCreateAttendanceCommandHandler>();

// SaaS Platform seeder
builder.Services.AddScoped<SaasPlatformSeeder>();

// ===== Validation =====

builder.Services.AddValidatorsFromAssemblyContaining<NanoKids.Application.Tenants.Validators.CreateTenantRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();

// Parent validators
builder.Services.AddScoped<NanoKids.Application.Parents.Validators.CreateParentDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.Parents.Validators.UpdateParentDtoValidator>();

// Student validators
builder.Services.AddScoped<NanoKids.Application.Students.Validators.CreateStudentDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.Students.Validators.UpdateStudentDtoValidator>();

// Role validators
builder.Services.AddScoped<NanoKids.Application.Roles.Validators.CreateRoleDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.Roles.Validators.UpdateRoleDtoValidator>();

// Staff validators
builder.Services.AddScoped<NanoKids.Application.Staff.Validators.CreateStaffDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.Staff.Validators.UpdateStaffDtoValidator>();

// Student daily tracking validators
builder.Services.AddScoped<NanoKids.Application.StudentDailyTracking.Validators.CreateStudentDailyTrackingDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.StudentDailyTracking.Validators.UpdateStudentDailyTrackingDtoValidator>();

// Student attendance validators
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Validators.CreateStudentAttendanceDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Validators.UpdateStudentAttendanceDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.StudentAttendance.Validators.BulkAttendanceDtoValidator>();

// ===== CORS Configuration =====

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ===== API Configuration =====

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Use string enum converter for JSON serialization
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ===== Swagger/OpenAPI with JWT Auth =====

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NanoKids API",
        Version = "v1",
        Description = "Multi-tenant SaaS API for kindergartens and nurseries"
    });

    // JWT Bearer authentication
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token. Example: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    // X-Tenant header for tenant identification
    options.AddSecurityDefinition("X-Tenant", new OpenApiSecurityScheme
    {
        Name = "X-Tenant",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Tenant identifier (subdomain). Example: demo, happykids"
    });

    // Apply security requirements to endpoints with [Authorize] attribute
    //options.OperationFilter<SecurityRequirementsOperationFilter>();

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement

    {

        [new OpenApiSecuritySchemeReference("Bearer", document)] = [],

        [new OpenApiSecuritySchemeReference("X-Tenant", document)] = []

    });
});

var app = builder.Build();

// ===== Middleware Pipeline =====

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "NanoKids API v1");
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
        options.EnablePersistAuthorization();
    });
}

//app.UseHttpsRedirection();

// CORS - MUST be before authentication/authorization
app.UseCors();

// Localization - Set culture based on Accept-Language header
app.UseNanoKidsLocalization();

// Multi-tenant middleware - MUST be before UseAuthentication/UseAuthorization
app.UseMultiTenant();

app.UseAuthentication();
app.UseAuthorization();

// Populate current context services (User, Tenant, Branch) - MUST be after authentication
app.UseMiddleware<CurrentContextMiddleware>();

app.MapControllers();

// ===== Seed SaaS Platform Data (Plans & Landing Content) =====
using (var scope = app.Services.CreateScope())
{
    try
    {
        var seeder = scope.ServiceProvider.GetRequiredService<SaasPlatformSeeder>();
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "Could not seed SaaS platform data. This is expected if migrations haven't been run yet.");
    }
}

app.Run();
