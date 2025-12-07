# NanoKids API Specification

## Base URL
`http://localhost:5072` (Development)
`https://api.nanokids.com` (Production)

## Authentication
All authenticated endpoints require JWT Bearer token in Authorization header:
```
Authorization: Bearer <token>
```

Multi-tenant endpoints additionally require:
```
X-Tenant: <tenant-identifier>
```

## Response Format
All endpoints return a consistent wrapper:
```typescript
interface Result<T> {
  success: boolean;
  data?: T;
  error?: string;
  validationErrors?: string[];
}
```

---

## Master Authentication (`/api/master/auth`)

### POST `/api/master/auth/login`
Login as SuperAdmin or CustomerServices.

**Request:**
```typescript
{
  email: string;
  password: string;
}
```

**Response:** `Result<LoginResponse>`
```typescript
{
  token: string;
  expiresAt: string; // ISO 8601
  user: {
    id: string; // UUID
    email: string;
    firstName: string | null;
    lastName: string | null;
    roles: string[]; // ["SuperAdmin"] or ["CustomerServices"]
  }
}
```

**Status Codes:**
- `200 OK` - Success
- `401 Unauthorized` - Invalid credentials

---

### GET `/api/master/auth/me`
Get current master user info.

**Auth:** Required (Bearer token)

**Response:** `Result<UserInfo>`
```typescript
{
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  roles: string[];
}
```

---

### POST `/api/master/auth/change-password`
Change current user's password.

**Auth:** Required

**Request:**
```typescript
{
  currentPassword: string;
  newPassword: string;
}
```

**Response:** `Result<void>`

---

### GET `/api/master/auth/users`
List all master users.

**Auth:** Required (SuperAdmin only)

**Response:** `Result<MasterUserResponse[]>`
```typescript
{
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  isActive: boolean;
  createdAt: string; // ISO 8601
  lastLoginAt: string | null; // ISO 8601
  roles: string[];
}
```

---

### POST `/api/master/auth/users`
Create a new master user.

**Auth:** Required (SuperAdmin only)

**Request:**
```typescript
{
  email: string;
  password: string;
  firstName: string | null;
  lastName: string | null;
  role: "SuperAdmin" | "CustomerServices";
}
```

**Response:** `Result<MasterUserResponse>` (201 Created)

---

### POST `/api/master/auth/users/{id}/activate`
Activate a master user.

**Auth:** Required (SuperAdmin only)

**Response:** `Result<void>`

---

### POST `/api/master/auth/users/{id}/deactivate`
Deactivate a master user.

**Auth:** Required (SuperAdmin only)

**Response:** `Result<void>`

---

## Tenant Management (`/api/tenants`)

### GET `/api/tenants`
List all tenants.

**Auth:** Required (SuperAdmin or CustomerServices)

**Response:** `Result<TenantListItem[]>`
```typescript
{
  id: string;
  identifier: string; // subdomain
  name: string | null;
  status: "Active" | "Suspended" | "Cancelled";
  createdAt: string; // ISO 8601
}
```

---

### GET `/api/tenants/{id}`
Get tenant by ID.

**Auth:** Required

**Response:** `Result<TenantResponse>`
```typescript
{
  id: string;
  identifier: string;
  name: string | null;
  adminEmail: string | null;
  status: "Active" | "Suspended" | "Cancelled";
  createdAt: string;
  hasDatabase: boolean;
}
```

---

### GET `/api/tenants/by-identifier/{identifier}`
Get tenant by subdomain identifier.

**Auth:** Required

**Response:** `Result<TenantResponse>`

---

### GET `/api/tenants/stats`
Get tenant statistics.

**Auth:** Required

**Response:** `Result<TenantStatsResponse>`
```typescript
{
  totalTenants: number;
  activeTenants: number;
  suspendedTenants: number;
  cancelledTenants: number;
}
```

---

### POST `/api/tenants`
Create a new tenant with database provisioning.

**Auth:** Required (SuperAdmin only)

**Request:**
```typescript
{
  identifier: string; // subdomain (e.g., "happykids")
  name: string; // display name
  adminEmail: string;
  connectionString?: string; // optional custom
  planId?: string; // default: "starter"
  studentLimit?: number; // default: 50
}
```

**Response:** `Result<TenantResponse>` (201 Created)

---

### PUT `/api/tenants/{id}`
Update tenant details.

**Auth:** Required (SuperAdmin only)

**Request:**
```typescript
{
  name?: string;
  adminEmail?: string;
  status?: "Active" | "Suspended" | "Cancelled";
}
```

**Response:** `Result<TenantResponse>`

---

### POST `/api/tenants/{id}/activate`
Activate a tenant.

**Auth:** Required (SuperAdmin only)

**Response:** `Result<void>`

---

### POST `/api/tenants/{id}/suspend`
Suspend a tenant.

**Auth:** Required (SuperAdmin only)

**Response:** `Result<void>`

---

### POST `/api/tenants/{id}/cancel`
Cancel tenant subscription (data retained).

**Auth:** Required (SuperAdmin only)

**Response:** `Result<void>`

---

### DELETE `/api/tenants/{id}?confirmDelete=true`
Permanently delete tenant and database.

**Auth:** Required (SuperAdmin only)

**Query Params:**
- `confirmDelete` (required): Must be `true` to confirm deletion

**Response:** `Result<void>`

---

### POST `/api/tenants/{id}/provision`
Manually provision tenant database.

**Auth:** Required (SuperAdmin only)

**Response:** `Result<void>`

---

## Tenant Authentication (`/api/tenant/tenantauth`)

**All endpoints require X-Tenant header.**

### POST `/api/tenant/tenantauth/login`
Login as tenant user.

**Auth:** None (Anonymous)

**Headers:**
```
X-Tenant: <tenant-identifier>
```

**Request:**
```typescript
{
  email: string;
  password: string;
}
```

**Response:** `Result<TenantLoginResponse>`
```typescript
{
  token: string;
  userId: string; // UUID
  email: string;
  fullName: string;
  roles: string[]; // ["TenantAdmin", "BranchManager", "Teacher", "Staff"]
  branchId: string | null; // UUID
  tenantId: string;
  tenantName: string;
}
```

---

### GET `/api/tenant/tenantauth/me`
Get current tenant user info.

**Auth:** Required (Bearer token + X-Tenant)

**Response:** `Result<TenantUserResponse>`
```typescript
{
  id: string; // UUID
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  roles: string[];
  branchId: string | null;
  isActive: boolean;
  createdAt: string; // ISO 8601
}
```

---

### GET `/api/tenant/tenantauth/users?page=1&pageSize=20`
List tenant users (paginated).

**Auth:** Required (TenantAdmin only)

**Query Params:**
- `page` (default: 1)
- `pageSize` (default: 20)

**Response:** `Result<{ users: TenantUserResponse[], totalCount: number, page: number, pageSize: number }>`

---

### POST `/api/tenant/tenantauth/users`
Register new tenant user.

**Auth:** Required (TenantAdmin only)

**Request:**
```typescript
{
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  roles: string[]; // ["TenantAdmin", "BranchManager", "Teacher", "Staff"]
  branchId: string | null; // UUID
}
```

**Response:** `Result<TenantUserResponse>` (201 Created)

---

### POST `/api/tenant/tenantauth/users/{id}/change-password`
Change user password.

**Auth:** Required (Self or TenantAdmin)

**Request:**
```typescript
{
  currentPassword: string;
  newPassword: string;
}
```

**Response:** `Result<string>` ("Password changed successfully")

---

### POST `/api/tenant/tenantauth/users/{id}/activate`
Activate a tenant user.

**Auth:** Required (TenantAdmin only)

**Response:** `Result<string>`

---

### POST `/api/tenant/tenantauth/users/{id}/deactivate`
Deactivate a tenant user.

**Auth:** Required (TenantAdmin only)

**Response:** `Result<string>`

---

## Authorization Policies

| Policy | Roles |
|--------|-------|
| `TenantFullAccess` | SuperAdmin |
| `TenantReadAccess` | SuperAdmin, CustomerServices |
| `TenantStatusManagement` | SuperAdmin |
| `TenantDelete` | SuperAdmin |
| `MasterUserManagement` | SuperAdmin |

---

## Enums

### TenantStatus
```typescript
enum TenantStatus {
  Active = 0,
  Suspended = 1,
  Cancelled = 2
}
```

### Master Roles
```typescript
type MasterRole = "SuperAdmin" | "CustomerServices";
```

### Tenant Roles
```typescript
type TenantRole = "TenantAdmin" | "BranchManager" | "Teacher" | "Staff";
```

---

## Error Handling

### Validation Errors
```json
{
  "success": false,
  "error": "Validation failed",
  "validationErrors": [
    "Email is required",
    "Password must be at least 8 characters"
  ]
}
```

### Not Found
```json
{
  "success": false,
  "error": "Tenant not found"
}
```

### Unauthorized
```json
{
  "success": false,
  "error": "Invalid email or password"
}
```

---

## JWT Claims

### Master User Token
```json
{
  "sub": "<user-id>",
  "email": "<email>",
  "name": "<first-name> <last-name>",
  "role": ["SuperAdmin"],
  "iss": "NanoKids.Api",
  "aud": "NanoKids.Clients",
  "exp": 1234567890
}
```

### Tenant User Token
```json
{
  "sub": "<user-id>",
  "email": "<email>",
  "name": "<first-name> <last-name>",
  "role": ["TenantAdmin"],
  "tenant_id": "<tenant-id>",
  "branch_id": "<branch-id>",
  "iss": "NanoKids.Api",
  "aud": "NanoKids.Clients",
  "exp": 1234567890
}
```

---

## Default Credentials

### Master Admin
- **Email:** `admin@nanokids.com`
- **Password:** `Admin@123`
- **Role:** SuperAdmin

### Demo Tenants
1. **Demo Kindergarten**
   - Identifier: `demo`
   - Admin: `admin@demo.nanokids.com` / `Admin@123`

2. **Happy Kids Nursery**
   - Identifier: `happykids`
   - Admin: `admin@happykids.nanokids.com` / `Admin@123`
