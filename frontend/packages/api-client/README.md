# @nanokids/api-client

TypeScript API client for NanoKids backend services.

## Installation

```bash
pnpm add @nanokids/api-client
```

## Usage

### Basic Setup

```typescript
import { createApiClient } from '@nanokids/api-client';

const api = createApiClient({
  baseURL: 'http://localhost:5072',
  getToken: () => localStorage.getItem('token'),
  getTenantId: () => localStorage.getItem('tenantId'),
  onUnauthorized: () => {
    // Handle logout
    localStorage.clear();
    window.location.href = '/login';
  },
});
```

### Master Authentication

```typescript
// Login as SuperAdmin/CustomerServices
const result = await api.masterAuth.login({
  email: 'admin@nanokids.com',
  password: 'Admin@123',
});

if (result.success) {
  const { token, user } = result.data!;
  localStorage.setItem('token', token);
  console.log('Logged in as:', user.email);
}
```

### Tenant Management

```typescript
// Get all tenants
const tenantsResult = await api.tenants.getAllTenants();

// Create new tenant
const newTenant = await api.tenants.createTenant({
  identifier: 'happykids',
  name: 'Happy Kids Nursery',
  adminEmail: 'admin@happykids.com',
  studentLimit: 100,
});

// Get tenant stats
const stats = await api.tenants.getTenantStats();
```

### Tenant Authentication

```typescript
// Set tenant context
api.setTenantIdGetter(() => 'happykids');

// Login as tenant user
const result = await api.tenantAuth.login({
  email: 'admin@happykids.nanokids.com',
  password: 'Admin@123',
});

// Get tenant users (TenantAdmin only)
const usersResult = await api.tenantAuth.getUsers(1, 20);
```

## API Services

### `masterAuth`
- `login(request)` - Login as master user
- `getCurrentUser()` - Get current user info
- `changePassword(request)` - Change password
- `getAllUsers()` - List all master users (SuperAdmin only)
- `createUser(request)` - Create master user (SuperAdmin only)
- `activateUser(userId)` - Activate user (SuperAdmin only)
- `deactivateUser(userId)` - Deactivate user (SuperAdmin only)

### `tenants`
- `getAllTenants()` - List all tenants
- `getTenantById(id)` - Get tenant by ID
- `getTenantByIdentifier(identifier)` - Get tenant by subdomain
- `getTenantStats()` - Get dashboard statistics
- `createTenant(request)` - Create new tenant (SuperAdmin only)
- `updateTenant(id, request)` - Update tenant (SuperAdmin only)
- `activateTenant(id)` - Activate tenant (SuperAdmin only)
- `suspendTenant(id)` - Suspend tenant (SuperAdmin only)
- `cancelTenant(id)` - Cancel subscription (SuperAdmin only)
- `deleteTenant(id)` - Permanently delete (SuperAdmin only)
- `provisionTenantDatabase(id)` - Provision database (SuperAdmin only)

### `tenantAuth`
- `login(request)` - Login as tenant user (requires X-Tenant header)
- `getCurrentUser()` - Get current user info
- `getUsers(page, pageSize)` - List users (TenantAdmin only)
- `registerUser(request)` - Create user (TenantAdmin only)
- `changePassword(userId, request)` - Change password
- `activateUser(userId)` - Activate user (TenantAdmin only)
- `deactivateUser(userId)` - Deactivate user (TenantAdmin only)

## Response Format

All API methods return a `Result<T>` wrapper:

```typescript
interface Result<T> {
  success: boolean;
  data?: T;
  error?: string;
  validationErrors?: string[];
}
```

## Error Handling

```typescript
const result = await api.masterAuth.login(credentials);

if (!result.success) {
  if (result.validationErrors) {
    console.error('Validation errors:', result.validationErrors);
  } else {
    console.error('Error:', result.error);
  }
}
```

## Types

All TypeScript types are exported:

```typescript
import type {
  LoginRequest,
  LoginResponse,
  TenantStatus,
  MasterRole,
  TenantRole,
  // ... and more
} from '@nanokids/api-client';
```
