# NanoKids Backend CRUD Operations Guide

## Complete Step-by-Step Guide for Creating CRUD Endpoints

This guide provides detailed instructions for implementing full CRUD operations in the NanoKids backend, using the **Class** entity as a reference implementation.

---

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Step 1: Create Domain Entity](#step-1-create-domain-entity)
3. [Step 2: Create Repository Interface](#step-2-create-repository-interface)
4. [Step 3: Implement Repository](#step-3-implement-repository)
5. [Step 4: Create DTOs](#step-4-create-dtos)
6. [Step 5: Create Validators](#step-5-create-validators)
7. [Step 6: Create Queries](#step-6-create-queries)
8. [Step 7: Create Commands](#step-7-create-commands)
9. [Step 8: Create Controller](#step-8-create-controller)
10. [Step 9: Register Services](#step-9-register-services)
11. [Complete Example Reference](#complete-example-reference)

---

## Architecture Overview

NanoKids follows **Clean Architecture** with clear separation of concerns:

```
NanoKids.Api (API Layer)
    └─→ Controllers (HTTP endpoints)
         └─→ Call Handlers

NanoKids.Application (Business Logic Layer)
    ├─→ DTOs (Data Transfer Objects)
    ├─→ Validators (FluentValidation)
    ├─→ Queries (Read operations)
    └─→ Commands (Write operations)
         └─→ Use Repositories

NanoKids.Infrastructure (Data Access Layer)
    └─→ Repositories (EF Core implementation)
         └─→ ApplicationDbContext

NanoKids.Core (Domain Layer)
    ├─→ Entities (Domain models)
    └─→ Interfaces (Repository contracts)
```

### Key Principles
- **Multi-Tenancy**: Branch-scoped entities automatically filtered by BranchId
- **Result Pattern**: All endpoints return `Result<T>` for consistent API responses
- **Validation**: FluentValidation for DTO validation before command execution
- **CQRS Lite**: Separate Query and Command handlers for read/write operations
- **Repository Pattern**: Abstract data access through interfaces

---

## Step 1: Create Domain Entity

**Location**: `NanoKids.Core/Entities/YourEntity.cs`

### 1.1 For Branch-Scoped Entities (Most Common)

Branch-scoped entities are automatically filtered by the current user's branch via EF global query filters.

```csharp
namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a [YourEntity] within a branch.
/// Automatically filtered by BranchId via EF global query filters.
/// </summary>
public class YourEntity : BranchScopedEntity
{
    // Required properties
    public string Name { get; set; } = null!;
    
    // Optional properties
    public string? Description { get; set; }
    
    // Value types
    public int Capacity { get; set; }
    public decimal Amount { get; set; }
    
    // Enums
    public YourEntityStatus Status { get; set; }
    
    // Soft delete flag
    public bool IsActive { get; set; } = true;
    
    // Foreign keys
    public Guid? RelatedEntityId { get; set; }
    
    // Navigation properties
    public RelatedEntity? RelatedEntity { get; set; }
    public ICollection<ChildEntity> ChildEntities { get; set; } = [];
}

/// <summary>
/// Enum for [YourEntity] status.
/// </summary>
public enum YourEntityStatus
{
    Active,
    Inactive,
    Pending
}
```

**Inherited from BranchScopedEntity**:
- `Guid Id` - Primary key
- `Guid BranchId` - Branch isolation (auto-filtered)
- `Branch Branch` - Navigation to branch
- `DateTime CreatedAt` - Auto-set on creation
- `DateTime? UpdatedAt` - Auto-set on update
- `bool IsDeleted` - Soft delete flag

### 1.2 For Tenant-Level Entities (Less Common)

For entities shared across all branches in a tenant (e.g., TenantSettings):

```csharp
namespace NanoKids.Core.Entities;

/// <summary>
/// Tenant-level entity, not branch-scoped.
/// </summary>
public class TenantLevelEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    // Additional properties...
}
```

**Inherited from BaseEntity**:
- `Guid Id`
- `DateTime CreatedAt`
- `DateTime? UpdatedAt`
- `bool IsDeleted`

### 1.3 Entity Design Guidelines

✅ **DO:**
- Use nullable reference types (`string?`) for optional fields
- Initialize collections to empty lists: `= []`
- Use descriptive names and XML documentation
- Include `IsActive` for soft deactivation
- Use enums for fixed status values
- Set sensible defaults (e.g., `IsActive = true`)

❌ **DON'T:**
- Don't add business logic to entities (keep them anemic)
- Don't expose setters for Id, CreatedAt, UpdatedAt
- Don't use complex computed properties
- Don't add EF configuration attributes (use Fluent API)

---

## Step 2: Create Repository Interface

**Location**: `NanoKids.Core/Interfaces/IYourEntityRepository.cs`

### 2.1 Standard Repository Interface

```csharp
using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

/// <summary>
/// Repository interface for YourEntity operations.
/// Defines data access contract for Application layer.
/// </summary>
public interface IYourEntityRepository
{
    // READ operations
    Task<YourEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<YourEntity>> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        Guid? branchId,
        bool? isActive,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    Task<int> GetCountAsync(
        Guid? branchId,
        bool? isActive,
        string? searchTerm, 
        CancellationToken cancellationToken = default);
    
    // WRITE operations
    Task<YourEntity> AddAsync(YourEntity entity, CancellationToken cancellationToken = default);
    Task<YourEntity> UpdateAsync(YourEntity entity, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    
    // VALIDATION helpers
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, Guid branchId, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
```

### 2.2 Custom Query Methods (Optional)

Add domain-specific queries as needed:

```csharp
// Custom queries for specific business needs
Task<IReadOnlyList<YourEntity>> GetByStatusAsync(YourEntityStatus status, CancellationToken cancellationToken = default);
Task<YourEntity?> GetWithChildrenAsync(Guid id, CancellationToken cancellationToken = default);
Task<int> GetActiveCountAsync(Guid branchId, CancellationToken cancellationToken = default);
```

### 2.3 Interface Design Guidelines

✅ **DO:**
- Return `Task<T?>` for single items (nullable)
- Return `Task<IReadOnlyList<T>>` for collections
- Return `Task<bool>` for existence checks
- Include `CancellationToken` on all async methods
- Provide default values for optional parameters

❌ **DON'T:**
- Don't return IQueryable (leaky abstraction)
- Don't add business logic (validation, calculations)
- Don't expose DbContext or EF types

---

## Step 3: Implement Repository

**Location**: `NanoKids.Infrastructure/Repositories/YourEntityRepository.cs`

### 3.1 Complete Repository Implementation

```csharp
using Microsoft.EntityFrameworkCore;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;
using NanoKids.Infrastructure.Persistence;

namespace NanoKids.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for YourEntity using EF Core.
/// Handles data access with automatic branch filtering.
/// </summary>
public class YourEntityRepository : IYourEntityRepository
{
    private readonly ApplicationDbContext _context;

    public YourEntityRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // ========================================
    // READ OPERATIONS
    // ========================================

    /// <summary>
    /// Get entity by ID with related data.
    /// </summary>
    public async Task<YourEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.YourEntities
            .Include(e => e.Branch)                    // Parent branch
            .Include(e => e.RelatedEntity)             // Foreign key relations
            .Include(e => e.ChildEntities)             // Child collections
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    /// <summary>
    /// Get paginated list with filters.
    /// Global query filter automatically applies BranchId filtering.
    /// </summary>
    public async Task<IReadOnlyList<YourEntity>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Guid? branchId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.YourEntities
            .Include(e => e.Branch)
            .Include(e => e.RelatedEntity)
            .Include(e => e.ChildEntities)
            .AsQueryable();

        // Apply filters
        if (branchId.HasValue)
            query = query.Where(e => e.BranchId == branchId.Value);

        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(e =>
                e.Name.ToLower().Contains(searchLower) ||
                (e.Description != null && e.Description.ToLower().Contains(searchLower)));
        }

        // Apply pagination and sorting
        return await query
            .OrderBy(e => e.Name)                      // Default sort
            .ThenByDescending(e => e.CreatedAt)        // Secondary sort
            .Skip((pageNumber - 1) * pageSize)         // Pagination offset
            .Take(pageSize)                            // Page size limit
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get total count with same filters as GetPagedAsync.
    /// </summary>
    public async Task<int> GetCountAsync(
        Guid? branchId,
        bool? isActive,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.YourEntities.AsQueryable();

        // Apply same filters as GetPagedAsync
        if (branchId.HasValue)
            query = query.Where(e => e.BranchId == branchId.Value);

        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(e =>
                e.Name.ToLower().Contains(searchLower) ||
                (e.Description != null && e.Description.ToLower().Contains(searchLower)));
        }

        return await query.CountAsync(cancellationToken);
    }

    // ========================================
    // WRITE OPERATIONS
    // ========================================

    /// <summary>
    /// Add new entity and reload with relationships.
    /// </summary>
    public async Task<YourEntity> AddAsync(YourEntity entity, CancellationToken cancellationToken = default)
    {
        _context.YourEntities.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        // Reload with relationships for DTO mapping
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    /// <summary>
    /// Update existing entity and reload with relationships.
    /// </summary>
    public async Task<YourEntity> UpdateAsync(YourEntity entity, CancellationToken cancellationToken = default)
    {
        _context.YourEntities.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        // Reload with relationships for DTO mapping
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    /// <summary>
    /// Soft delete entity with business rule validation.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YourEntities
            .Include(e => e.ChildEntities)             // Load children for validation
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (entity == null)
            return false;

        // Business rule: Cannot delete if has active children
        var hasActiveChildren = entity.ChildEntities.Any(c => !c.IsDeleted);
        if (hasActiveChildren)
            throw new InvalidOperationException(
                "Cannot delete entity with active children. Please remove or reassign children first.");

        // Soft delete
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    // ========================================
    // VALIDATION HELPERS
    // ========================================

    /// <summary>
    /// Check if entity exists.
    /// </summary>
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.YourEntities
            .AnyAsync(e => e.Id == id && !e.IsDeleted, cancellationToken);
    }

    /// <summary>
    /// Check if name is unique within branch (for create/update validation).
    /// </summary>
    public async Task<bool> NameExistsAsync(
        string name, 
        Guid branchId, 
        Guid? excludeId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.YourEntities
            .Where(e => e.BranchId == branchId && e.Name == name && !e.IsDeleted);

        if (excludeId.HasValue)
            query = query.Where(e => e.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
```

### 3.2 Repository Implementation Guidelines

✅ **DO:**
- Use `.Include()` to eagerly load navigation properties
- Reload entities after Add/Update to get fresh navigation properties
- Use soft delete (`IsDeleted = true`) instead of hard delete
- Set `UpdatedAt = DateTime.UtcNow` on updates
- Validate business rules before delete
- Use `.AsQueryable()` for building dynamic filters
- Apply consistent sorting (e.g., by Name, then CreatedAt)

❌ **DON'T:**
- Don't catch exceptions (let them bubble up)
- Don't add business logic (belongs in Commands)
- Don't return IQueryable from repository methods
- Don't use lazy loading (explicit Include instead)

---

## Step 4: Create DTOs

**Location**: `NanoKids.Application/YourEntities/DTOs/YourEntityDTOs.cs`

### 4.1 Read DTO (Response)

```csharp
namespace NanoKids.Application.YourEntities.DTOs;

/// <summary>
/// DTO for returning YourEntity data to API clients.
/// Includes computed properties and formatted data.
/// </summary>
public record YourEntityDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public string Status { get; init; } = null!;              // Enum as string
    public bool IsActive { get; init; }
    
    // Branch information
    public Guid BranchId { get; init; }
    public string BranchName { get; init; } = null!;
    
    // Related entity information (if applicable)
    public Guid? RelatedEntityId { get; init; }
    public string? RelatedEntityName { get; init; }
    
    // Computed properties
    public int ChildCount { get; init; }                       // Count of related entities
    public decimal UtilizationRate { get; init; }              // Calculated percentage
    
    // Audit information
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}
```

### 4.2 Create DTO (Request)

```csharp
/// <summary>
/// DTO for creating a new YourEntity.
/// All required fields must be provided by client.
/// </summary>
public record CreateYourEntityDto
{
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public YourEntityStatus Status { get; init; }
    public Guid BranchId { get; init; }
    public Guid? RelatedEntityId { get; init; }
    public bool IsActive { get; init; } = true;               // Default value
}
```

### 4.3 Update DTO (Request)

```csharp
/// <summary>
/// DTO for updating an existing YourEntity.
/// Does not include Id (passed in URL) or BranchId (immutable).
/// </summary>
public record UpdateYourEntityDto
{
    public string Name { get; init; } = null!;
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public YourEntityStatus Status { get; init; }
    public Guid? RelatedEntityId { get; init; }
    public bool IsActive { get; init; }
}
```

### 4.4 DTO Design Guidelines

✅ **DO:**
- Use `record` types for immutability
- Use `init` setters (immutable after construction)
- Include XML documentation
- Convert enums to strings in DTOs for API clarity
- Include related entity names (not just IDs)
- Add computed properties for client convenience
- Set sensible defaults in Create DTOs

❌ **DON'T:**
- Don't include `Id` in Create DTO
- Don't include `CreatedAt`/`UpdatedAt` in Create/Update DTOs
- Don't expose navigation properties (use IDs and names)
- Don't include `IsDeleted` in DTOs
- Don't make BranchId editable in Update DTO (immutable)

---

## Step 5: Create Validators

**Location**: `NanoKids.Application/YourEntities/Validators/YourEntityValidators.cs`

### 5.1 Create DTO Validator

```csharp
using FluentValidation;
using NanoKids.Application.YourEntities.DTOs;

namespace NanoKids.Application.YourEntities.Validators;

/// <summary>
/// Validator for CreateYourEntityDto.
/// Validates all input before entity creation.
/// </summary>
public class CreateYourEntityDtoValidator : AbstractValidator<CreateYourEntityDto>
{
    public CreateYourEntityDtoValidator()
    {
        // Name validation
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(128).WithMessage("Name cannot exceed 128 characters")
            .Matches(@"^[a-zA-Z0-9\s\-]+$").WithMessage("Name can only contain letters, numbers, spaces, and hyphens");

        // Description validation (optional)
        RuleFor(x => x.Description)
            .MaximumLength(512).WithMessage("Description cannot exceed 512 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        // Numeric validations
        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Capacity cannot exceed 100");

        // Enum validation
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid status value");

        // Foreign key validation
        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch ID is required");

        // Conditional validation
        RuleFor(x => x.RelatedEntityId)
            .NotEmpty().WithMessage("Related entity is required")
            .When(x => x.Status == YourEntityStatus.Active);
    }
}
```

### 5.2 Update DTO Validator

```csharp
/// <summary>
/// Validator for UpdateYourEntityDto.
/// Similar rules to Create but may have different requirements.
/// </summary>
public class UpdateYourEntityDtoValidator : AbstractValidator<UpdateYourEntityDto>
{
    public UpdateYourEntityDtoValidator()
    {
        // Same validation rules as Create
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(128).WithMessage("Name cannot exceed 128 characters");

        RuleFor(x => x.Description)
            .MaximumLength(512).WithMessage("Description cannot exceed 512 characters");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Capacity cannot exceed 100");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid status");
    }
}
```

### 5.3 Validation Guidelines

✅ **DO:**
- Validate all required fields with `.NotEmpty()`
- Set maximum lengths for strings
- Validate numeric ranges with `.GreaterThan()`, `.LessThanOrEqualTo()`
- Use `.IsInEnum()` for enum validation
- Add regex patterns for format validation (email, phone, etc.)
- Use `.When()` for conditional validation
- Provide clear, user-friendly error messages

❌ **DON'T:**
- Don't validate database constraints (uniqueness, existence) here
- Don't add business logic (belongs in Command handlers)
- Don't throw exceptions (return validation errors)

### 5.4 Common Validation Patterns

```csharp
// Email validation
RuleFor(x => x.Email)
    .EmailAddress().WithMessage("Invalid email address");

// Phone validation
RuleFor(x => x.Phone)
    .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number");

// URL validation
RuleFor(x => x.Website)
    .Must(BeAValidUrl).WithMessage("Invalid URL");

// Date range validation
RuleFor(x => x.StartDate)
    .LessThan(x => x.EndDate).WithMessage("Start date must be before end date");

// Custom validation method
private bool BeAValidUrl(string? url)
{
    if (string.IsNullOrWhiteSpace(url)) return true;
    return Uri.TryCreate(url, UriKind.Absolute, out _);
}
```

---

## Step 6: Create Queries

Queries handle all READ operations (GET endpoints).

### 6.1 Get Paginated List Query

**Location**: `NanoKids.Application/YourEntities/Queries/GetYourEntitiesQuery.cs`

```csharp
using NanoKids.Application.Common.Models;
using NanoKids.Application.YourEntities.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.YourEntities.Queries;

/// <summary>
/// Query to retrieve paginated list of YourEntities with filters.
/// </summary>
public record GetYourEntitiesQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? BranchId { get; init; }
    public bool? IsActive { get; init; }
    public string? SearchTerm { get; init; }
}

/// <summary>
/// Handler for GetYourEntitiesQuery.
/// Retrieves paginated data and maps to DTOs.
/// </summary>
public class GetYourEntitiesQueryHandler
{
    private readonly IYourEntityRepository _repository;

    public GetYourEntitiesQueryHandler(IYourEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<YourEntityDto>> Handle(
        GetYourEntitiesQuery query, 
        CancellationToken cancellationToken = default)
    {
        // Get total count
        var totalCount = await _repository.GetCountAsync(
            query.BranchId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        // Get paged data
        var entities = await _repository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.BranchId,
            query.IsActive,
            query.SearchTerm,
            cancellationToken);

        // Map to DTOs
        var items = entities.Select(e => new YourEntityDto
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            Capacity = e.Capacity,
            Status = e.Status.ToString(),                      // Enum to string
            IsActive = e.IsActive,
            BranchId = e.BranchId,
            BranchName = e.Branch.Name,
            RelatedEntityId = e.RelatedEntityId,
            RelatedEntityName = e.RelatedEntity?.Name,
            ChildCount = e.ChildEntities.Count,
            UtilizationRate = e.ChildEntities.Count / (decimal)e.Capacity * 100,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt ?? DateTime.UtcNow
        }).ToList();

        return new PagedResult<YourEntityDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
}
```

### 6.2 Get By ID Query

**Location**: `NanoKids.Application/YourEntities/Queries/GetYourEntityByIdQuery.cs`

```csharp
using NanoKids.Application.YourEntities.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.YourEntities.Queries;

/// <summary>
/// Query to retrieve a single YourEntity by ID.
/// </summary>
public record GetYourEntityByIdQuery(Guid Id);

/// <summary>
/// Handler for GetYourEntityByIdQuery.
/// </summary>
public class GetYourEntityByIdQueryHandler
{
    private readonly IYourEntityRepository _repository;

    public GetYourEntityByIdQueryHandler(IYourEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<YourEntityDto?> Handle(
        GetYourEntityByIdQuery query, 
        CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (entity == null)
            return null;

        // Map to DTO
        return new YourEntityDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Capacity = entity.Capacity,
            Status = entity.Status.ToString(),
            IsActive = entity.IsActive,
            BranchId = entity.BranchId,
            BranchName = entity.Branch.Name,
            RelatedEntityId = entity.RelatedEntityId,
            RelatedEntityName = entity.RelatedEntity?.Name,
            ChildCount = entity.ChildEntities.Count,
            UtilizationRate = entity.ChildEntities.Count / (decimal)entity.Capacity * 100,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
```

### 6.3 Query Handler Guidelines

✅ **DO:**
- Return `PagedResult<T>` for list queries
- Return `T?` (nullable) for single item queries
- Map entities to DTOs (never return entities directly)
- Calculate computed properties during mapping
- Convert enums to strings for API responses
- Use projection (Select) to avoid loading unnecessary data

❌ **DON'T:**
- Don't modify data in queries (read-only)
- Don't throw exceptions for "not found" (return null)
- Don't add business logic (belongs in Commands)

---

## Step 7: Create Commands

Commands handle all WRITE operations (POST, PUT, DELETE endpoints).

### 7.1 Create Command

**Location**: `NanoKids.Application/YourEntities/Commands/CreateYourEntityCommand.cs`

```csharp
using NanoKids.Application.YourEntities.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.YourEntities.Commands;

/// <summary>
/// Command to create a new YourEntity.
/// </summary>
public record CreateYourEntityCommand(CreateYourEntityDto Dto);

/// <summary>
/// Handler for CreateYourEntityCommand.
/// Validates business rules and creates entity.
/// </summary>
public class CreateYourEntityCommandHandler
{
    private readonly IYourEntityRepository _repository;

    public CreateYourEntityCommandHandler(IYourEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<YourEntityDto> Handle(
        CreateYourEntityCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Business rule validation: Check if name is unique
        var nameExists = await _repository.NameExistsAsync(
            dto.Name, 
            dto.BranchId, 
            null, 
            cancellationToken);
        
        if (nameExists)
            throw new InvalidOperationException($"A {nameof(YourEntity)} with the name '{dto.Name}' already exists in this branch.");

        // Business rule validation: Validate related entity exists
        if (dto.RelatedEntityId.HasValue)
        {
            var relatedExists = await _repository.RelatedEntityExistsAsync(
                dto.RelatedEntityId.Value, 
                cancellationToken);
            
            if (!relatedExists)
                throw new InvalidOperationException("Related entity not found.");
        }

        // Create entity
        var entity = new YourEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Capacity = dto.Capacity,
            Status = dto.Status,
            BranchId = dto.BranchId,
            RelatedEntityId = dto.RelatedEntityId,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Save to database
        var created = await _repository.AddAsync(entity, cancellationToken);

        // Map to DTO and return
        return new YourEntityDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            Capacity = created.Capacity,
            Status = created.Status.ToString(),
            IsActive = created.IsActive,
            BranchId = created.BranchId,
            BranchName = created.Branch.Name,
            RelatedEntityId = created.RelatedEntityId,
            RelatedEntityName = created.RelatedEntity?.Name,
            ChildCount = created.ChildEntities.Count,
            UtilizationRate = 0, // New entity has no children
            CreatedAt = created.CreatedAt,
            UpdatedAt = created.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
```

### 7.2 Update Command

**Location**: `NanoKids.Application/YourEntities/Commands/UpdateYourEntityCommand.cs`

```csharp
using NanoKids.Application.YourEntities.DTOs;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.YourEntities.Commands;

/// <summary>
/// Command to update an existing YourEntity.
/// </summary>
public record UpdateYourEntityCommand(Guid Id, UpdateYourEntityDto Dto);

/// <summary>
/// Handler for UpdateYourEntityCommand.
/// Validates business rules and updates entity.
/// </summary>
public class UpdateYourEntityCommandHandler
{
    private readonly IYourEntityRepository _repository;

    public UpdateYourEntityCommandHandler(IYourEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<YourEntityDto?> Handle(
        UpdateYourEntityCommand command, 
        CancellationToken cancellationToken = default)
    {
        var dto = command.Dto;

        // Get existing entity
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            return null;

        // Business rule validation: Check if new name is unique (excluding current entity)
        var nameExists = await _repository.NameExistsAsync(
            dto.Name, 
            entity.BranchId, 
            command.Id, 
            cancellationToken);
        
        if (nameExists)
            throw new InvalidOperationException($"A {nameof(YourEntity)} with the name '{dto.Name}' already exists in this branch.");

        // Business rule validation: Validate related entity exists
        if (dto.RelatedEntityId.HasValue)
        {
            var relatedExists = await _repository.RelatedEntityExistsAsync(
                dto.RelatedEntityId.Value, 
                cancellationToken);
            
            if (!relatedExists)
                throw new InvalidOperationException("Related entity not found.");
        }

        // Update entity properties
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.Capacity = dto.Capacity;
        entity.Status = dto.Status;
        entity.RelatedEntityId = dto.RelatedEntityId;
        entity.IsActive = dto.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;

        // Save changes
        var updated = await _repository.UpdateAsync(entity, cancellationToken);

        // Map to DTO and return
        return new YourEntityDto
        {
            Id = updated.Id,
            Name = updated.Name,
            Description = updated.Description,
            Capacity = updated.Capacity,
            Status = updated.Status.ToString(),
            IsActive = updated.IsActive,
            BranchId = updated.BranchId,
            BranchName = updated.Branch.Name,
            RelatedEntityId = updated.RelatedEntityId,
            RelatedEntityName = updated.RelatedEntity?.Name,
            ChildCount = updated.ChildEntities.Count,
            UtilizationRate = updated.ChildEntities.Count / (decimal)updated.Capacity * 100,
            CreatedAt = updated.CreatedAt,
            UpdatedAt = updated.UpdatedAt ?? DateTime.UtcNow
        };
    }
}
```

### 7.3 Delete Command

**Location**: `NanoKids.Application/YourEntities/Commands/DeleteYourEntityCommand.cs`

```csharp
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.YourEntities.Commands;

/// <summary>
/// Command to soft-delete a YourEntity.
/// </summary>
public record DeleteYourEntityCommand(Guid Id);

/// <summary>
/// Handler for DeleteYourEntityCommand.
/// Performs soft delete with business rule validation.
/// </summary>
public class DeleteYourEntityCommandHandler
{
    private readonly IYourEntityRepository _repository;

    public DeleteYourEntityCommandHandler(IYourEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        DeleteYourEntityCommand command, 
        CancellationToken cancellationToken = default)
    {
        // Repository handles business rule validation and soft delete
        return await _repository.DeleteAsync(command.Id, cancellationToken);
    }
}
```

### 7.4 Command Handler Guidelines

✅ **DO:**
- Validate business rules (uniqueness, existence, state transitions)
- Throw `InvalidOperationException` with clear messages for business rule violations
- Set `CreatedAt` and `UpdatedAt` timestamps
- Generate `Guid.NewGuid()` for new entity IDs
- Return DTOs (not entities)
- Return `null` for "not found" in Update (let controller handle 404)
- Use repository validation methods (ExistsAsync, NameExistsAsync)

❌ **DON'T:**
- Don't validate DTO format (that's done by FluentValidation)
- Don't catch exceptions (let them bubble to controller)
- Don't modify BranchId (immutable for branch-scoped entities)
- Don't hard delete (use soft delete via IsDeleted flag)

---

## Step 8: Create Controller

**Location**: `NanoKids/Controllers/YourEntitiesController.cs`

### 8.1 Complete Controller Implementation

```csharp
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.YourEntities.Commands;
using NanoKids.Application.YourEntities.DTOs;
using NanoKids.Application.YourEntities.Queries;
using NanoKids.Application.YourEntities.Validators;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller for managing YourEntity CRUD operations.
/// All endpoints require authentication and return Result&lt;T&gt; wrapper.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]  // Require authentication for all endpoints
public class YourEntitiesController : ControllerBase
{
    // Inject handlers and validators
    private readonly GetYourEntitiesQueryHandler _getListHandler;
    private readonly GetYourEntityByIdQueryHandler _getByIdHandler;
    private readonly CreateYourEntityCommandHandler _createHandler;
    private readonly UpdateYourEntityCommandHandler _updateHandler;
    private readonly DeleteYourEntityCommandHandler _deleteHandler;
    private readonly CreateYourEntityDtoValidator _createValidator;
    private readonly UpdateYourEntityDtoValidator _updateValidator;

    public YourEntitiesController(
        GetYourEntitiesQueryHandler getListHandler,
        GetYourEntityByIdQueryHandler getByIdHandler,
        CreateYourEntityCommandHandler createHandler,
        UpdateYourEntityCommandHandler updateHandler,
        DeleteYourEntityCommandHandler deleteHandler,
        CreateYourEntityDtoValidator createValidator,
        UpdateYourEntityDtoValidator updateValidator)
    {
        _getListHandler = getListHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    // ========================================
    // GET ENDPOINTS (Queries)
    // ========================================

    /// <summary>
    /// Get paginated list of YourEntities with optional filters.
    /// </summary>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 10)</param>
    /// <param name="branchId">Filter by branch ID (optional)</param>
    /// <param name="isActive">Filter by active status (optional)</param>
    /// <param name="searchTerm">Search in name and description (optional)</param>
    /// <returns>Paginated list of YourEntityDto</returns>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<YourEntityDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<YourEntityDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<YourEntityDto>>>> GetYourEntities(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetYourEntitiesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                IsActive = isActive,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<YourEntityDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<YourEntityDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific YourEntity by ID.
    /// </summary>
    /// <param name="id">Entity ID</param>
    /// <returns>YourEntityDto if found</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 200)]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 404)]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 400)]
    public async Task<ActionResult<Result<YourEntityDto>>> GetYourEntityById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetYourEntityByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<YourEntityDto>.Fail("YourEntity not found"));

            return Ok(Result<YourEntityDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<YourEntityDto>.Fail(ex.Message));
        }
    }

    // ========================================
    // POST ENDPOINT (Create)
    // ========================================

    /// <summary>
    /// Create a new YourEntity.
    /// </summary>
    /// <param name="dto">Entity creation data</param>
    /// <returns>Created YourEntityDto with location header</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 201)]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 400)]
    public async Task<ActionResult<Result<YourEntityDto>>> CreateYourEntity(
        [FromBody] CreateYourEntityDto dto)
    {
        try
        {
            // Validate DTO
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<YourEntityDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            // Execute command
            var result = await _createHandler.Handle(new CreateYourEntityCommand(dto));
            
            // Return 201 Created with Location header
            return CreatedAtAction(
                nameof(GetYourEntityById), 
                new { id = result.Id }, 
                Result<YourEntityDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            // Business rule violation
            return BadRequest(Result<YourEntityDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            // Unexpected error
            return BadRequest(Result<YourEntityDto>.Fail(ex.Message));
        }
    }

    // ========================================
    // PUT ENDPOINT (Update)
    // ========================================

    /// <summary>
    /// Update an existing YourEntity.
    /// </summary>
    /// <param name="id">Entity ID</param>
    /// <param name="dto">Entity update data</param>
    /// <returns>Updated YourEntityDto</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 200)]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 404)]
    [ProducesResponseType(typeof(Result<YourEntityDto>), 400)]
    public async Task<ActionResult<Result<YourEntityDto>>> UpdateYourEntity(
        Guid id, 
        [FromBody] UpdateYourEntityDto dto)
    {
        try
        {
            // Validate DTO
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<YourEntityDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            // Execute command
            var result = await _updateHandler.Handle(new UpdateYourEntityCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<YourEntityDto>.Fail("YourEntity not found"));

            return Ok(Result<YourEntityDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            // Business rule violation
            return BadRequest(Result<YourEntityDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            // Unexpected error
            return BadRequest(Result<YourEntityDto>.Fail(ex.Message));
        }
    }

    // ========================================
    // DELETE ENDPOINT (Soft Delete)
    // ========================================

    /// <summary>
    /// Delete a YourEntity (soft delete).
    /// </summary>
    /// <param name="id">Entity ID</param>
    /// <returns>Success result</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteYourEntity(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteYourEntityCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("YourEntity not found"));

            return Ok(Result.Ok());
        }
        catch (InvalidOperationException ex)
        {
            // Business rule violation (e.g., has active children)
            return BadRequest(Result.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            // Unexpected error
            return BadRequest(Result.Fail(ex.Message));
        }
    }
}
```

### 8.2 Controller Guidelines

✅ **DO:**
- Use `[ApiController]` attribute for automatic model validation
- Use `[Route("api/[controller]")]` for REST conventions
- Add `[Authorize]` for authentication requirement
- Use XML documentation (`///`) for Swagger
- Add `[ProducesResponseType]` for all possible responses
- Return `Result<T>` wrapper for consistency
- Validate DTOs with FluentValidation before command execution
- Return `201 Created` with `Location` header for POST
- Return `404 Not Found` when entity doesn't exist
- Return `400 Bad Request` for validation or business rule errors
- Catch `InvalidOperationException` separately from generic `Exception`

❌ **DON'T:**
- Don't return entities directly (always use DTOs)
- Don't add business logic in controllers
- Don't catch and swallow exceptions
- Don't use `[HttpPatch]` (use `[HttpPut]` for updates)
- Don't return different result types from success/error paths

### 8.3 HTTP Status Code Guidelines

| Status | When to Use | Example |
|--------|-------------|---------|
| **200 OK** | Successful GET, PUT, DELETE | Entity retrieved/updated/deleted |
| **201 Created** | Successful POST | New entity created |
| **400 Bad Request** | Validation error, business rule violation | Invalid DTO, duplicate name |
| **404 Not Found** | Entity doesn't exist | GET/PUT/DELETE non-existent entity |
| **401 Unauthorized** | Not authenticated | Missing/invalid JWT token |
| **403 Forbidden** | Not authorized | Insufficient permissions |
| **500 Internal Server Error** | Unhandled exception | Database error, bug |

---

## Step 9: Register Services

**Location**: `NanoKids/Program.cs`

### 9.1 Register All Services

Add the following registrations in `Program.cs`:

```csharp
// Repository registration
builder.Services.AddScoped<NanoKids.Core.Interfaces.IYourEntityRepository, 
    NanoKids.Infrastructure.Repositories.YourEntityRepository>();

// Query handlers registration
builder.Services.AddScoped<NanoKids.Application.YourEntities.Queries.GetYourEntitiesQueryHandler>();
builder.Services.AddScoped<NanoKids.Application.YourEntities.Queries.GetYourEntityByIdQueryHandler>();

// Command handlers registration
builder.Services.AddScoped<NanoKids.Application.YourEntities.Commands.CreateYourEntityCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.YourEntities.Commands.UpdateYourEntityCommandHandler>();
builder.Services.AddScoped<NanoKids.Application.YourEntities.Commands.DeleteYourEntityCommandHandler>();

// Validators registration
builder.Services.AddScoped<NanoKids.Application.YourEntities.Validators.CreateYourEntityDtoValidator>();
builder.Services.AddScoped<NanoKids.Application.YourEntities.Validators.UpdateYourEntityDtoValidator>();
```

### 9.2 Service Registration Guidelines

✅ **DO:**
- Use `AddScoped` for repositories and handlers (per-request lifetime)
- Use fully qualified names to avoid ambiguity
- Group related registrations together
- Add comments for clarity

❌ **DON'T:**
- Don't use `AddSingleton` for repositories (DbContext is scoped)
- Don't use `AddTransient` (unnecessary overhead)

---

## Step 10: Configure EF Core DbContext

### 10.1 Add DbSet to ApplicationDbContext

**Location**: `NanoKids.Infrastructure/Persistence/ApplicationDbContext.cs`

```csharp
public DbSet<YourEntity> YourEntities => Set<YourEntity>();
```

### 10.2 Configure Entity in OnModelCreating

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // YourEntity configuration
    modelBuilder.Entity<YourEntity>(entity =>
    {
        // Table name
        entity.ToTable("YourEntities");

        // Primary key
        entity.HasKey(e => e.Id);

        // Indexes
        entity.HasIndex(e => e.Name);
        entity.HasIndex(e => e.BranchId);
        entity.HasIndex(e => e.IsDeleted);
        entity.HasIndex(e => new { e.BranchId, e.Name }).IsUnique();

        // String properties
        entity.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(128);

        entity.Property(e => e.Description)
            .HasMaxLength(512);

        // Enum conversion
        entity.Property(e => e.Status)
            .HasConversion<string>();

        // Relationships
        entity.HasOne(e => e.Branch)
            .WithMany(b => b.YourEntities)
            .HasForeignKey(e => e.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.RelatedEntity)
            .WithMany()
            .HasForeignKey(e => e.RelatedEntityId)
            .OnDelete(DeleteBehavior.SetNull);

        // Global query filter for branch scope
        entity.HasQueryFilter(e => !e.IsDeleted);
    });
}
```

### 10.3 Create and Apply Migration

```powershell
# From solution root
cd NanoKids.Infrastructure

# Create migration
dotnet ef migrations add AddYourEntity --project ../NanoKids.Infrastructure.csproj --startup-project ../NanoKids/NanoKids.Api.csproj --context ApplicationDbContext

# Apply migration
dotnet ef database update --project ../NanoKids.Infrastructure.csproj --startup-project ../NanoKids/NanoKids.Api.csproj --context ApplicationDbContext
```

---

## Complete Example Reference

### Class Entity (Reference Implementation)

The **Class** entity in NanoKids demonstrates all CRUD patterns:

**Files Structure**:
```
NanoKids.Core/
  └─ Entities/
      └─ Class.cs                          ✅ Domain entity
  └─ Interfaces/
      └─ IClassRepository.cs               ✅ Repository interface

NanoKids.Infrastructure/
  └─ Repositories/
      └─ ClassRepository.cs                ✅ Repository implementation

NanoKids.Application/
  └─ Classes/
      ├─ DTOs/
      │   └─ ClassDTOs.cs                  ✅ ClassDto, CreateClassDto, UpdateClassDto
      ├─ Validators/
      │   └─ ClassValidators.cs            ✅ Create/Update validators
      ├─ Queries/
      │   ├─ GetClassesQuery.cs            ✅ List query with pagination
      │   └─ GetClassByIdQuery.cs          ✅ Single item query
      └─ Commands/
          ├─ CreateClassCommand.cs         ✅ Create command
          ├─ UpdateClassCommand.cs         ✅ Update command
          └─ DeleteClassCommand.cs         ✅ Delete command

NanoKids/
  └─ Controllers/
      └─ ClassesController.cs              ✅ Full CRUD controller
```

**Key Features Demonstrated**:
- ✅ Branch-scoped entity with BranchId filtering
- ✅ Enum (AgeGroup) with string conversion
- ✅ Foreign key relationship (TeacherId → Staff)
- ✅ Collection navigation (Students)
- ✅ Computed properties (StudentCount, UtilizationRate)
- ✅ Business rule validation (capacity limits, unique names)
- ✅ Soft delete with child entity checks
- ✅ Pagination with search and filters
- ✅ FluentValidation for DTOs
- ✅ Result pattern for consistent responses
- ✅ XML documentation for Swagger

---

## Testing Your CRUD Endpoints

### Using Swagger UI

1. **Run the application**:
   ```bash
   cd NanoKids
   dotnet run
   ```

2. **Open Swagger**: https://localhost:7183/swagger

3. **Authenticate**:
   - Click "Authorize" button
   - Login with tenant credentials to get JWT token
   - Paste token into authorization field

4. **Test Endpoints**:
   - **GET /api/yourentities** - List with pagination
   - **GET /api/yourentities/{id}** - Get single item
   - **POST /api/yourentities** - Create new item
   - **PUT /api/yourentities/{id}** - Update existing item
   - **DELETE /api/yourentities/{id}** - Delete item

### Sample Request/Response

**Create Request (POST /api/yourentities)**:
```json
{
  "name": "Morning Group",
  "description": "Morning session for 3-4 year olds",
  "capacity": 25,
  "status": "Active",
  "branchId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "relatedEntityId": null,
  "isActive": true
}
```

**Success Response (201 Created)**:
```json
{
  "success": true,
  "data": {
    "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
    "name": "Morning Group",
    "description": "Morning session for 3-4 year olds",
    "capacity": 25,
    "status": "Active",
    "isActive": true,
    "branchId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "branchName": "Main Branch",
    "relatedEntityId": null,
    "relatedEntityName": null,
    "childCount": 0,
    "utilizationRate": 0,
    "createdAt": "2025-12-10T10:30:00Z",
    "updatedAt": "2025-12-10T10:30:00Z"
  },
  "error": null,
  "validationErrors": null
}
```

**Validation Error Response (400 Bad Request)**:
```json
{
  "success": false,
  "data": null,
  "error": "Validation failed",
  "validationErrors": [
    "Name is required",
    "Capacity must be greater than 0"
  ]
}
```

---

## Step 11: Add Arabic Localization

NanoKids supports **Arabic (ar) and English (en)** localization using .NET Resource files (.resx). The culture is automatically detected from the `Accept-Language` HTTP header.

### 11.1 Localization Architecture

**Files Structure**:
```
NanoKids.Core/
  └─ Resources/
      ├─ LocalizationService.cs          # Static service for accessing translations
      ├─ Messages.resx                   # English messages (default)
      ├─ Messages.ar.resx                # Arabic translations
      └─ Messages.Designer.cs            # Auto-generated (don't edit)

NanoKids/
  └─ Middleware/
      └─ LocalizationMiddleware.cs       # Sets culture from Accept-Language header
```

**How It Works**:
1. Client sends `Accept-Language: ar` header
2. `LocalizationMiddleware` sets `CultureInfo.CurrentCulture` to "ar"
3. `LocalizationService.GetMessage(key)` retrieves Arabic translation from `Messages.ar.resx`
4. API returns localized error/success messages

### 11.2 Add Message Keys to LocalizationService.cs

**Location**: `NanoKids.Core/Resources/LocalizationService.cs`

Add your entity's message keys to the `MessageKeys` class:

```csharp
public static class MessageKeys
{
    // ... existing keys ...

    // YourEntity Messages
    public const string YourEntity_NotFound = "YourEntity_NotFound";
    public const string YourEntity_CreateSuccess = "YourEntity_CreateSuccess";
    public const string YourEntity_UpdateSuccess = "YourEntity_UpdateSuccess";
    public const string YourEntity_DeleteSuccess = "YourEntity_DeleteSuccess";
    public const string YourEntity_NameExists = "YourEntity_NameExists";
    public const string YourEntity_CannotDelete = "YourEntity_CannotDelete";
    public const string YourEntity_InvalidStatus = "YourEntity_InvalidStatus";
    public const string YourEntity_CapacityExceeded = "YourEntity_CapacityExceeded";
}
```

### 11.3 Add English Messages to Messages.resx

**Location**: `NanoKids.Core/Resources/Messages.resx`

Open the file and add entries **before** the closing `</root>` tag:

```xml
  <!-- YourEntity Messages -->
  <data name="YourEntity_NotFound" xml:space="preserve">
    <value>YourEntity not found</value>
  </data>
  <data name="YourEntity_CreateSuccess" xml:space="preserve">
    <value>YourEntity created successfully</value>
  </data>
  <data name="YourEntity_UpdateSuccess" xml:space="preserve">
    <value>YourEntity updated successfully</value>
  </data>
  <data name="YourEntity_DeleteSuccess" xml:space="preserve">
    <value>YourEntity deleted successfully</value>
  </data>
  <data name="YourEntity_NameExists" xml:space="preserve">
    <value>A YourEntity with the name '{0}' already exists in this branch</value>
  </data>
  <data name="YourEntity_CannotDelete" xml:space="preserve">
    <value>Cannot delete YourEntity with active children. Please remove or reassign children first</value>
  </data>
  <data name="YourEntity_InvalidStatus" xml:space="preserve">
    <value>Invalid status transition</value>
  </data>
  <data name="YourEntity_CapacityExceeded" xml:space="preserve">
    <value>Capacity cannot exceed {0}</value>
  </data>
</root>
```

### 11.4 Add Arabic Translations to Messages.ar.resx

**Location**: `NanoKids.Core/Resources/Messages.ar.resx`

Add matching Arabic translations **before** the closing `</root>` tag:

```xml
  <!-- رسائل YourEntity -->
  <data name="YourEntity_NotFound" xml:space="preserve">
    <value>لم يتم العثور على الكيان</value>
  </data>
  <data name="YourEntity_CreateSuccess" xml:space="preserve">
    <value>تم إنشاء الكيان بنجاح</value>
  </data>
  <data name="YourEntity_UpdateSuccess" xml:space="preserve">
    <value>تم تحديث الكيان بنجاح</value>
  </data>
  <data name="YourEntity_DeleteSuccess" xml:space="preserve">
    <value>تم حذف الكيان بنجاح</value>
  </data>
  <data name="YourEntity_NameExists" xml:space="preserve">
    <value>الكيان بالاسم '{0}' موجود بالفعل في هذا الفرع</value>
  </data>
  <data name="YourEntity_CannotDelete" xml:space="preserve">
    <value>لا يمكن حذف الكيان المرتبط بعناصر نشطة. يرجى إزالة أو إعادة تعيين العناصر أولاً</value>
  </data>
  <data name="YourEntity_InvalidStatus" xml:space="preserve">
    <value>انتقال حالة غير صالح</value>
  </data>
  <data name="YourEntity_CapacityExceeded" xml:space="preserve">
    <value>لا يمكن أن تتجاوز السعة {0}</value>
  </data>
</root>
```

### 11.5 Common Arabic Translations Reference

Use these for consistent naming across entities:

| English | Arabic | Usage |
|---------|--------|-------|
| not found | لم يتم العثور على | Entity not found messages |
| created successfully | تم إنشاء ... بنجاح | Create success |
| updated successfully | تم تحديث ... بنجاح | Update success |
| deleted successfully | تم حذف ... بنجاح | Delete success |
| already exists | موجود بالفعل | Duplicate validation |
| is required | مطلوب | Required field validation |
| cannot exceed | لا يمكن أن يتجاوز | Max length/range validation |
| must be at least | يجب أن يكون على الأقل | Min length/range validation |
| must be between | يجب أن يكون بين | Range validation |
| invalid | غير صالح | Invalid format |
| cannot delete | لا يمكن حذف | Delete restriction |

### 11.6 Use Localized Messages in Command Handlers

**Update CreateCommand** to use localized messages:

```csharp
public async Task<YourEntityDto> Handle(
    CreateYourEntityCommand command, 
    CancellationToken cancellationToken = default)
{
    var dto = command.Dto;

    // Business rule validation with localized message
    var nameExists = await _repository.NameExistsAsync(dto.Name, dto.BranchId, null, cancellationToken);
    if (nameExists)
    {
        var message = LocalizationService.GetMessage(
            MessageKeys.YourEntity_NameExists, 
            null, 
            dto.Name);  // Parameters for formatted string
        throw new InvalidOperationException(message);
    }

    // Create entity
    var entity = new YourEntity
    {
        // ... properties ...
    };

    var created = await _repository.AddAsync(entity, cancellationToken);

    // Map to DTO and return
    return new YourEntityDto { /* ... */ };
}
```

**Update DeleteCommand** with localized error:

```csharp
public async Task<bool> Handle(
    DeleteYourEntityCommand command, 
    CancellationToken cancellationToken = default)
{
    var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
    if (entity == null)
        return false;

    // Business rule: Cannot delete if has active children
    var hasActiveChildren = entity.ChildEntities.Any(c => !c.IsDeleted);
    if (hasActiveChildren)
    {
        var message = LocalizationService.GetMessage(MessageKeys.YourEntity_CannotDelete);
        throw new InvalidOperationException(message);
    }

    return await _repository.DeleteAsync(command.Id, cancellationToken);
}
```

### 11.7 Use Localized Messages in Controllers

Controllers automatically return localized messages when exceptions are thrown. For explicit messages:

```csharp
[HttpGet("{id:guid}")]
public async Task<ActionResult<Result<YourEntityDto>>> GetYourEntityById(Guid id)
{
    try
    {
        var result = await _getByIdHandler.Handle(new GetYourEntityByIdQuery(id));
        
        if (result == null)
        {
            var message = LocalizationService.GetMessage(MessageKeys.YourEntity_NotFound);
            return NotFound(Result<YourEntityDto>.Fail(message));
        }

        return Ok(Result<YourEntityDto>.Ok(result));
    }
    catch (Exception ex)
    {
        return BadRequest(Result<YourEntityDto>.Fail(ex.Message));
    }
}
```

### 11.8 Use Localized Messages in Validators

For FluentValidation, you can use localized error messages:

```csharp
public class CreateYourEntityDtoValidator : AbstractValidator<CreateYourEntityDto>
{
    public CreateYourEntityDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(x => LocalizationService.GetMessage(
                MessageKeys.Validation_Required, 
                null, 
                "Name"))
            .MaximumLength(128)
            .WithMessage(x => LocalizationService.GetMessage(
                MessageKeys.Validation_MaxLength, 
                null, 
                "Name", 
                128));

        RuleFor(x => x.Capacity)
            .GreaterThan(0)
            .WithMessage(x => LocalizationService.GetMessage(
                MessageKeys.Validation_Range, 
                null, 
                "Capacity", 
                1, 
                100))
            .LessThanOrEqualTo(100)
            .WithMessage(x => LocalizationService.GetMessage(
                MessageKeys.YourEntity_CapacityExceeded, 
                null, 
                100));
    }
}
```

### 11.9 Testing Localization

**Test with English (Default)**:
```bash
curl -X GET "https://localhost:7183/api/yourentities/123" \
  -H "Accept-Language: en" \
  -H "Authorization: Bearer {token}"

# Response:
{
  "success": false,
  "error": "YourEntity not found",
  "data": null,
  "validationErrors": null
}
```

**Test with Arabic**:
```bash
curl -X GET "https://localhost:7183/api/yourentities/123" \
  -H "Accept-Language: ar" \
  -H "Authorization: Bearer {token}"

# Response:
{
  "success": false,
  "error": "لم يتم العثور على الكيان",
  "data": null,
  "validationErrors": null
}
```

**Test in Swagger**:
1. Open Swagger UI: https://localhost:7183/swagger
2. Click "Try it out" on any endpoint
3. Add custom header: `Accept-Language: ar`
4. Execute request
5. See Arabic error messages in response

### 11.10 Localization Best Practices

✅ **DO:**
- Always add message keys to `MessageKeys` class for type safety
- Add both English and Arabic translations simultaneously
- Use `{0}`, `{1}` placeholders for dynamic values
- Keep messages concise and user-friendly
- Use consistent terminology across entities
- Test with both languages before deployment
- Use `LocalizationService.GetMessage()` for all user-facing messages

❌ **DON'T:**
- Don't hardcode English messages in exceptions
- Don't skip Arabic translations (breaks UX for Arabic users)
- Don't use different message formats for same entity types
- Don't translate technical logs or debug messages
- Don't use complex sentence structures (harder to translate)
- Don't forget to pass parameters for formatted messages

### 11.11 Complete Localization Example (Class Entity)

**MessageKeys** (already exists):
```csharp
public const string Class_NotFound = "Class_NotFound";
public const string Class_CreateSuccess = "Class_CreateSuccess";
public const string Class_UpdateSuccess = "Class_UpdateSuccess";
public const string Class_DeleteSuccess = "Class_DeleteSuccess";
```

**Messages.resx** (English):
```xml
<data name="Class_NotFound" xml:space="preserve">
  <value>Class not found</value>
</data>
<data name="Class_CreateSuccess" xml:space="preserve">
  <value>Class created successfully</value>
</data>
```

**Messages.ar.resx** (Arabic):
```xml
<data name="Class_NotFound" xml:space="preserve">
  <value>لم يتم العثور على الفصل</value>
</data>
<data name="Class_CreateSuccess" xml:space="preserve">
  <value>تم إنشاء الفصل بنجاح</value>
</data>
```

**Usage in Command**:
```csharp
// In CreateClassCommandHandler
if (nameExists)
{
    throw new InvalidOperationException(
        LocalizationService.GetMessage(MessageKeys.Class_NameExists, null, dto.Name));
}
```

---

## Summary Checklist

When implementing CRUD for a new entity, complete these steps:

- [ ] **Step 1**: Create entity class (inherit from `BranchScopedEntity`)
- [ ] **Step 2**: Create repository interface in `Core/Interfaces`
- [ ] **Step 3**: Implement repository in `Infrastructure/Repositories`
- [ ] **Step 4**: Create DTOs (Read, Create, Update)
- [ ] **Step 5**: Create FluentValidation validators
- [ ] **Step 6**: Create Query handlers (List + ById)
- [ ] **Step 7**: Create Command handlers (Create, Update, Delete)
- [ ] **Step 8**: Create Controller with all CRUD endpoints
- [ ] **Step 9**: Register services in `Program.cs`
- [ ] **Step 10**: Configure entity in `ApplicationDbContext`
- [ ] **Step 11**: Add Arabic localization (Message keys + translations)
- [ ] **Step 12**: Create and apply EF migration
- [ ] **Step 13**: Test endpoints with both English and Arabic via Swagger UI

---

## Best Practices Summary

### DO ✅
- Follow Clean Architecture separation
- Use `BranchScopedEntity` for branch-isolated data
- Return `Result<T>` from all controller endpoints
- Validate with FluentValidation before commands
- Soft delete with `IsDeleted` flag
- Use descriptive exception messages
- Document all public APIs with XML comments
- Include Swagger response type attributes
- Eagerly load navigation properties with `.Include()`
- Map entities to DTOs (never expose entities)

### DON'T ❌
- Don't add business logic to entities
- Don't return entities from controllers
- Don't hard delete data
- Don't catch and swallow exceptions
- Don't use lazy loading
- Don't expose IQueryable from repositories
- Don't validate business rules in validators (use command handlers)
- Don't modify `BranchId` after creation
- Don't use `AddTransient` or `AddSingleton` for repositories

---

## Need Help?

Refer to the **Class** entity implementation in the codebase for a complete working example of all patterns described in this guide.

**Key Reference Files**:
- `NanoKids.Core/Entities/Class.cs`
- `NanoKids.Infrastructure/Repositories/ClassRepository.cs`
- `NanoKids.Application/Classes/**/*.cs`
- `NanoKids/Controllers/ClassesController.cs`
