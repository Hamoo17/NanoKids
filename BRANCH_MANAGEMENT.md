# Branch Management Implementation Summary

## Overview
This document describes the implementation of branch management features, including default branch seeding, tenant admin all-branch access, and the branch selector UI component.

## Backend Implementation

### 1. Database Entities

**Branch Entity** (`NanoKids.Core/Entities/Branch.cs`)
- Already exists with properties: Id, Name, Address, Phone, Email, IsActive, CreatedAt, UpdatedAt

**ApplicationUser** (`NanoKids.Infrastructure/Identity/ApplicationUser.cs`)
- Has optional `BranchId` property (null for Tenant Admins who can access all branches)

### 2. Services & Context

**CurrentUserService** (`NanoKids.Infrastructure/Services/CurrentUserService.cs`)
- **NEW**: Added `BranchId` property to track user's assigned branch
- **NEW**: Added `HasAllBranchAccess` property (returns true if BranchId is null and user is tenant user)

**CurrentContextMiddleware** (`NanoKids/Middleware/CurrentContextMiddleware.cs`)
- **UPDATED**: Now populates `CurrentUserService.BranchId` from JWT "branch_id" claim
- Also populates `CurrentBranchService.BranchId` for request-level branch context

**TenantDatabaseSeeder** (`NanoKids.Infrastructure/Services/TenantDatabaseSeeder.cs`)
- **ALREADY IMPLEMENTED**: Seeds default branch "{tenantName} - Main Branch" on tenant creation
- **ALREADY IMPLEMENTED**: Creates admin user with `BranchId = null` for all-branch access

### 3. API Layer

**Branch DTOs** (`NanoKids.Application/Branches/DTOs/BranchDTOs.cs`)
```csharp
public record BranchDto(Guid Id, string Name, string? Address, string? Phone, string? Email, bool IsActive, DateTime CreatedAt);
public record CreateBranchDto(...);
public record UpdateBranchDto(...);
```

**Branch Repository** (`NanoKids.Infrastructure/Repositories/BranchRepository.cs`)
- **NEW**: Implements `IBranchRepository` interface
- Methods:
  - `GetByIdAsync`: Get single branch
  - `GetPagedAsync`: Get paginated list with filters (status, search)
  - `GetAllActiveAsync`: Get all active branches
  - `GetUserBranchesAsync(Guid? userBranchId)`: 
    - If `userBranchId` is null → return all active branches (Tenant Admin)
    - Otherwise → return only the user's assigned branch

**Query Handlers** (`NanoKids.Application/Branches/Queries/GetBranchesQuery.cs`)
- `GetBranchesQueryHandler`: Paginated list with filters
- `GetUserBranchesQueryHandler`: Returns branches accessible to user based on BranchId

**BranchesController** (`NanoKids/Controllers/BranchesController.cs`)
- `GET /api/branches`: Paginated list with filters (pageNumber, pageSize, isActive, searchTerm)
- `GET /api/branches/my-branches`: Returns user's accessible branches
  - Uses `CurrentUserService.BranchId` to determine access level
  - Tenant Admin (BranchId = null) → all active branches
  - Other users → only their assigned branch

### 4. Dependency Injection

**Program.cs** - Added services:
```csharp
builder.Services.AddScoped<IBranchRepository, BranchRepository>();
builder.Services.AddScoped<GetBranchesQueryHandler>();
builder.Services.AddScoped<GetUserBranchesQueryHandler>();
```

## Frontend Implementation

### 1. API Client Package

**Branch Service** (`frontend/packages/api-client/src/branches.ts`)
- **NEW**: `BranchService` class extending `ApiClient`
- Methods:
  - `getBranches(params?)`: Get paginated list with filters
  - `getMyBranches()`: Get branches accessible to current user

**Types** (`frontend/packages/api-client/src/types.ts`)
- **MOVED**: `PagedResult<T>` interface moved from classes.ts to types.ts for reusability

**API Client Factory** (`frontend/packages/api-client/src/index.ts`)
- **UPDATED**: Added `branches` service to `NanoKidsApiClient`
- Exported `BranchDto` and `GetBranchesParams` types

### 2. Branch Selector Component

**BranchSelector** (`frontend/apps/tenant-app/src/components/BranchSelector.tsx`)
- **NEW**: React component using shadcn/ui Select component
- Features:
  - Fetches user's accessible branches using `apiClient.branches.getMyBranches()`
  - Auto-selects user's assigned branch from localStorage 'tenant_user'
  - If Tenant Admin (no branchId), selects first branch by default
  - Stores selected branch in localStorage as 'selected_branch_id'
  - Calls optional `onBranchChange` callback when branch changes
  - Shows single branch as static text (no dropdown) if only 1 branch
  - Shows Building2 icon from lucide-react
  - Handles loading and error states

**AppLayout Integration** (`frontend/apps/tenant-app/src/components/AppLayout.tsx`)
- **UPDATED**: Added `<BranchSelector />` component to app header
- Positioned between tenant name and account menu
- Hidden on mobile devices (visible only on md+ screens)

## How It Works

### Backend Flow

1. **Tenant Creation**:
   - `TenantDatabaseSeeder` creates default branch: "{tenantName} - Main Branch"
   - Creates admin user with `BranchId = null`

2. **User Login** (`TenantAuthService.LoginAsync`):
   - Returns `BranchId` in login response (null for Tenant Admin)
   - JWT token includes "branch_id" claim (if BranchId is not null)

3. **Request Processing**:
   - `CurrentContextMiddleware` populates `CurrentUserService.BranchId` from JWT claim
   - `CurrentUserService.HasAllBranchAccess` returns true if BranchId is null

4. **Branch Access** (`GET /api/branches/my-branches`):
   - Controller uses `CurrentUserService.BranchId`
   - `GetUserBranchesQueryHandler` returns:
     - All active branches if `userBranchId` is null (Tenant Admin)
     - Only assigned branch if `userBranchId` has value

### Frontend Flow

1. **Login**:
   - User logs in, receives `branchId` in response
   - Stored in localStorage as part of 'tenant_user' object

2. **BranchSelector Mount**:
   - Calls `apiClient.branches.getMyBranches()`
   - Receives branches based on user's access level
   - Auto-selects user's assigned branch (or first branch for Tenant Admin)
   - Stores selection in localStorage as 'selected_branch_id'

3. **Branch Selection**:
   - User changes branch via dropdown
   - Updates localStorage 'selected_branch_id'
   - Triggers optional callback for parent components to refresh data

4. **Future API Calls**:
   - Components can read 'selected_branch_id' from localStorage
   - Send as `X-Branch` header to filter data by specific branch
   - Backend `CurrentBranchService` uses this for query filtering

## Key Design Decisions

### Why BranchId in CurrentUserService?
- Represents the **user's assigned branch** (from database)
- Immutable per request (comes from JWT)
- Used to determine **what branches the user can access**

### Why CurrentBranchService Still Exists?
- Represents the **current branch context** for the request
- Can be overridden via X-Branch header
- Used for **data filtering** in repositories (EF global query filters)

### Why Store selected_branch_id in localStorage?
- Persists user's branch selection across page refreshes
- Allows Tenant Admin to focus on one branch at a time
- Can be sent as X-Branch header in future API calls

## Testing Checklist

Backend:
- [x] Default branch seeded on tenant creation
- [x] Admin user created with BranchId = null
- [x] `GET /api/branches/my-branches` returns all branches for Tenant Admin
- [x] `GET /api/branches/my-branches` returns only assigned branch for other users
- [x] CurrentUserService.BranchId populated from JWT
- [x] CurrentUserService.HasAllBranchAccess returns true for Tenant Admin

Frontend:
- [ ] BranchSelector loads branches on mount
- [ ] BranchSelector auto-selects user's assigned branch
- [ ] Tenant Admin sees all branches in dropdown
- [ ] Non-admin users see only their assigned branch (or static text if 1 branch)
- [ ] Selected branch stored in localStorage
- [ ] Branch change triggers callback
- [ ] Component handles loading and error states

## Future Enhancements

1. **Branch Context Provider**:
   - Create React Context to share selected branch across components
   - Avoid localStorage reads in every component

2. **Auto-Refresh on Branch Change**:
   - Implement callback in AppLayout to refresh current page data
   - Or use React Context to trigger data reloads

3. **X-Branch Header Interceptor**:
   - Update API client to automatically send X-Branch header
   - Read from localStorage 'selected_branch_id'

4. **Branch Statistics in Dashboard**:
   - Show branch-specific stats when branch is selected
   - Filter data by CurrentBranchService.BranchId in queries

## Files Changed/Created

### Backend
- **Created**:
  - `NanoKids.Core/Interfaces/IBranchRepository.cs`
  - `NanoKids.Infrastructure/Repositories/BranchRepository.cs`
  - `NanoKids.Application/Branches/DTOs/BranchDTOs.cs`
  - `NanoKids.Application/Branches/Validators/BranchValidators.cs`
  - `NanoKids.Application/Branches/Queries/GetBranchesQuery.cs`
  - `NanoKids/Controllers/BranchesController.cs`

- **Modified**:
  - `NanoKids.Infrastructure/Services/CurrentUserService.cs` (added BranchId, HasAllBranchAccess)
  - `NanoKids/Middleware/CurrentContextMiddleware.cs` (populate CurrentUserService.BranchId)
  - `NanoKids/Program.cs` (register branch services)

### Frontend
- **Created**:
  - `frontend/packages/api-client/src/branches.ts`
  - `frontend/apps/tenant-app/src/components/BranchSelector.tsx`

- **Modified**:
  - `frontend/packages/api-client/src/types.ts` (added PagedResult interface)
  - `frontend/packages/api-client/src/classes.ts` (import PagedResult from types)
  - `frontend/packages/api-client/src/index.ts` (add branches service)
  - `frontend/apps/tenant-app/src/components/AppLayout.tsx` (integrate BranchSelector)

## Conclusion

The branch management system is now fully implemented:
1. ✅ Default branch seeded on tenant creation
2. ✅ Tenant Admin has access to all branches (BranchId = null)
3. ✅ Branch selector UI component with shadcn/ui
4. ✅ API endpoint to fetch user's accessible branches
5. ✅ Branch selection persisted in localStorage

The system is ready for testing and can be extended with additional features like branch-specific filtering in data queries.
