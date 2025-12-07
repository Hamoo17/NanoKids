---
applyTo: '**'
---

# NanoKids Frontend Instructions

## Overview

This document provides comprehensive guidelines for developing the NanoKids frontend applications. The frontend consists of a Next.js 15 monorepo with two separate applications sharing a common API client.

## Project Structure

```
frontend/
├── apps/
│   ├── master-console/   → Super Admin dashboard (port 3001)
│   │   └── src/
│   │       ├── app/          → Pages (Next.js App Router)
│   │       ├── components/   → Shared React components
│   │       └── lib/          → Utility functions
│   │
│   └── tenant-app/       → Tenant/Branch user portal (port 3002)
│       └── src/
│           ├── app/          → Pages (Next.js App Router)
│           ├── components/   → Shared React components
│           └── lib/          → Utility functions (api-utils.ts)
│
└── packages/
    └── api-client/       → Shared TypeScript API client
        └── src/
            ├── client.ts       → Base ApiClient class
            ├── types.ts        → Shared TypeScript types
            ├── masterAuth.ts   → Master authentication service
            ├── tenantAuth.ts   → Tenant authentication service
            ├── tenants.ts      → Tenant management service
            ├── classes.ts      → Class management service
            └── index.ts        → Public exports

```

## Tech Stack

| Technology | Version | Purpose |
|------------|---------|---------|
| **Next.js** | 15.5.7 | React framework with App Router |
| **React** | 18.3.1 | UI library |
| **TypeScript** | 5.9.3 | Type safety |
| **Tailwind CSS** | 3.4.18 | Utility-first CSS framework |
| **shadcn/ui** | Latest | Component library (both apps) |
| **Radix UI** | Latest | Unstyled, accessible components |
| **Axios** | Latest | HTTP client for API calls |
| **pnpm** | 8.15.0 | Package manager with workspaces |

## Architecture Patterns

### 1. Application Architecture

#### **master-console** (Super Admin Dashboard)
- **Purpose**: Manage tenants, users, subscriptions, and system-wide settings
- **Port**: 3001
- **Authentication**: Master identity with JWT tokens
- **Styling**: Tailwind CSS + shadcn/ui components
- **API Client**: Uses `createApiClient()` from `@nanokids/api-client`
- **Routes**:
  - `/login` - Master admin authentication
  - `/dashboard` - System statistics and overview
  - `/tenants` - Tenant CRUD operations
  - `/users` - Master user management

#### **tenant-app** (Tenant Portal)
- **Purpose**: Manage students, staff, classes, and day-to-day operations
- **Port**: 3002
- **Authentication**: Tenant identity with JWT tokens + tenant ID
- **Styling**: Tailwind CSS + shadcn/ui components
- **API Client**: Uses `createApiClient()` with dynamic baseURL
- **Multi-tenancy**: Subdomain-based routing (e.g., `demo.nanokids.com`)
- **Routes**:
  - `/login` - Tenant user authentication
  - `/dashboard` - Tenant statistics and overview
  - `/students` - Student management
  - `/classes` - Class management (full CRUD implementation)
  - `/users` - Staff/teacher management

### 2. API Client Architecture

The `@nanokids/api-client` package provides a type-safe, axios-based API client with:

#### **Base Client** (`client.ts`)
```typescript
export class ApiClient {
  protected client: AxiosInstance;
  
  constructor(config: ApiClientConfig) {
    // Setup axios with interceptors
    // Add JWT token to Authorization header
    // Add X-Tenant header for multi-tenancy
    // Handle 401 unauthorized errors
  }
}
```

**Key Features**:
- Request interceptor: Adds `Authorization: Bearer <token>` header
- Request interceptor: Adds `X-Tenant: <tenantId>` header (if provided)
- Response interceptor: Transforms errors to `Result<T>` format
- Response interceptor: Calls `onUnauthorized()` callback on 401 errors

#### **Service Pattern**
Each service extends `ApiClient` and provides domain-specific methods:

```typescript
export class ClassService extends ApiClient {
  async getClasses(params: GetClassesParams): Promise<Result<PagedResult<ClassDto>>> {
    const { data } = await this.client.get<Result<PagedResult<ClassDto>>>('/api/classes', { params });
    return data;
  }
  
  async createClass(dto: CreateClassDto): Promise<Result<ClassDto>> {
    const { data } = await this.client.post<Result<ClassDto>>('/api/classes', dto);
    return data;
  }
}
```

#### **Factory Pattern** (`index.ts`)
```typescript
export class NanoKidsApiClient {
  public masterAuth: MasterAuthService;
  public tenantAuth: TenantAuthService;
  public tenants: TenantService;
  public classes: ClassService;
  
  constructor(config: ApiClientConfig) {
    this.masterAuth = new MasterAuthService(config);
    this.tenantAuth = new TenantAuthService(config);
    this.tenants = new TenantService(config);
    this.classes = new ClassService(config);
  }
}

// Convenience factory
export function createApiClient(config?: Partial<ApiClientConfig>): NanoKidsApiClient {
  return new NanoKidsApiClient({
    baseURL: config?.baseURL || process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072',
    ...config
  });
}
```

### 3. Multi-Tenancy Pattern (tenant-app only)

#### **Dynamic API URL Construction** (`lib/api-utils.ts`)
```typescript
export function getApiBaseUrl(): string {
  // Localhost: use environment variable
  if (hostname === 'localhost') {
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }

  // Production: extract subdomain and construct API URL
  // demo.nanokids.com → demo.api.nanokids.com
  const tenantId = parts[0];
  const domain = parts.slice(1).join('.');
  return `https://${tenantId}.api.${domain}`;
}

export function getTenantIdFromSubdomain(): string | null {
  // Extract tenant ID from subdomain
  // demo.nanokids.com → "demo"
}
```

#### **Usage in Components**
```typescript
// Login page: Set up API client with tenant context
const baseURL = getApiBaseUrl();
const tenantId = getTenantIdFromSubdomain() || formTenantId;

const api = createApiClient({
  baseURL,
  tenantId: tenantId,
});

const result = await api.tenantAuth.login({ email, password });
```

### 4. Layout Pattern

#### **Root Layout** (`app/layout.tsx`)
- Global HTML structure
- Font configuration (Inter)
- Global CSS imports
- Metadata (title, description)

#### **Dashboard Layout** (`app/dashboard/layout.tsx`)
- Wraps authenticated pages with `AppLayout` component
- Provides navigation sidebar and header
- Handles authentication state

#### **AppLayout Component** (`components/AppLayout.tsx`)
**Features**:
- Responsive drawer sidebar (collapsed on mobile, expanded on desktop)
- Top app bar with menu toggle, app name, and user account menu
- Navigation menu with icons and active state highlighting
- User profile dropdown with roles and logout
- Mobile overlay when drawer is open
- Auto-close drawer on mobile after navigation

**Key State**:
```typescript
const [user, setUser] = useState<any>(null);
const [isDrawerOpen, setIsDrawerOpen] = useState(false); // Mobile: closed by default
const [isDesktop, setIsDesktop] = useState(false);
const [isAccountMenuOpen, setIsAccountMenuOpen] = useState(false);
```

**Responsive Behavior**:
- Desktop (≥1024px): Drawer auto-opens, no overlay
- Mobile (<1024px): Drawer closed by default, shows overlay when open
- Drawer width: 256px (w-64)
- App bar height: 56px mobile, 64px desktop (h-14 sm:h-16)

## Component Patterns

### 1. Page Components

#### **Structure Template**
```typescript
'use client'; // Always include for interactive pages

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { createApiClient } from '@nanokids/api-client';
import type { EntityDto } from '@nanokids/api-client';

export default function EntityPage() {
  const router = useRouter();
  const [items, setItems] = useState<EntityDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    loadItems();
  }, []);

  const loadItems = async () => {
    try {
      setLoading(true);
      const api = createApiClient({
        getToken: () => localStorage.getItem('token'),
      });
      
      const result = await api.entity.getAll();
      
      if (result.success && result.data) {
        setItems(result.data.items);
      } else {
        setError(result.error || 'Failed to load items');
      }
    } catch (err: any) {
      setError(err.error || 'An unexpected error occurred');
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div>Loading...</div>;
  if (error) return <div className="text-red-600">{error}</div>;

  return (
    <div>
      <h2 className="text-3xl font-bold mb-6">Entity Management</h2>
      {/* Content */}
    </div>
  );
}
```

### 2. Form Patterns

#### **Controlled Form with Validation**
```typescript
interface FormData {
  name: string;
  email: string;
  capacity: number;
}

const [formData, setFormData] = useState<FormData>({
  name: '',
  email: '',
  capacity: 20
});

const [formErrors, setFormErrors] = useState<Partial<Record<keyof FormData, string>>>({});

const validateForm = (): boolean => {
  const errors: Partial<Record<keyof FormData, string>> = {};
  
  if (!formData.name.trim()) {
    errors.name = 'Name is required';
  }
  
  if (!/\S+@\S+\.\S+/.test(formData.email)) {
    errors.email = 'Invalid email address';
  }
  
  if (formData.capacity < 1 || formData.capacity > 100) {
    errors.capacity = 'Capacity must be between 1 and 100';
  }
  
  setFormErrors(errors);
  return Object.keys(errors).length === 0;
};

const handleSubmit = async (e: FormEvent) => {
  e.preventDefault();
  
  if (!validateForm()) return;
  
  // API call
};
```

### 3. Authentication Flow

#### **Login Page Pattern**
```typescript
'use client';

import { useState, FormEvent, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { createApiClient } from '@nanokids/api-client';

export default function LoginPage() {
  const router = useRouter();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      const api = createApiClient();
      const result = await api.masterAuth.login({ email, password });

      if (result.success && result.data) {
        localStorage.setItem('token', result.data.token);
        localStorage.setItem('user', JSON.stringify(result.data.user));
        router.push('/dashboard');
      } else {
        setError(result.error || 'Login failed');
      }
    } catch (err: any) {
      setError(err.error || 'An unexpected error occurred');
    } finally {
      setLoading(false);
    }
  };

  // UI with error handling
}
```

#### **Protected Page Pattern**
```typescript
useEffect(() => {
  const token = localStorage.getItem('token');
  const userStr = localStorage.getItem('user');

  if (!token || !userStr) {
    router.push('/login');
    return;
  }

  setUser(JSON.parse(userStr));
}, [router]);
```

### 4. Dashboard Statistics Pattern

```typescript
const stats = [
  {
    name: 'Total Students',
    value: '156',
    change: '+12%',
    changeType: 'increase',
    icon: <svg>...</svg>,
    bgColor: 'bg-blue-100',
    iconColor: 'text-blue-600',
  },
  // More stats...
];

return (
  <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 sm:gap-6">
    {stats.map((stat) => (
      <div key={stat.name} className="bg-white rounded-lg shadow p-6">
        <div className="flex items-center justify-between">
          <div>
            <p className="text-sm font-medium text-gray-600">{stat.name}</p>
            <p className="text-3xl font-bold text-gray-900">{stat.value}</p>
          </div>
          <div className={`p-3 ${stat.bgColor} rounded-full`}>
            {stat.icon}
          </div>
        </div>
      </div>
    ))}
  </div>
);
```

## Styling Guidelines

### Tailwind CSS (Both Apps)

**Use Tailwind for**:
- Layout utilities (flex, grid, spacing)
- Responsive design (sm:, md:, lg:, xl:)
- Typography (text-xl, font-bold, text-gray-600)
- Colors (bg-white, text-blue-600, hover:bg-gray-100)
- Shadows and borders (shadow-lg, rounded-lg, border)

**Common Patterns**:
```typescript
// Responsive card
<div className="bg-white rounded-lg sm:rounded-xl shadow hover:shadow-lg transition-shadow p-4 sm:p-6">

// Responsive grid
<div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 sm:gap-6">

// Responsive text
<h1 className="text-2xl sm:text-3xl lg:text-4xl font-bold text-gray-900">

// Button with hover
<button className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 transition-colors">
```

### shadcn/ui (Both Apps)

**When to use shadcn/ui**:
- All UI components (buttons, inputs, cards, tables)
- Complex forms with validation feedback
- Data tables with sorting and pagination
- Dialogs/modals for create/edit operations
- Select dropdowns and command palettes
- Badges for status indicators
- Toast notifications and alerts

**shadcn/ui Philosophy**:
- Copy-paste components directly into your project
- Full control over component code
- Built on Radix UI primitives for accessibility
- Styled with Tailwind CSS
- TypeScript-first

**Installation**:
```bash
# Initialize shadcn/ui in an app
cd apps/tenant-app
npx shadcn@latest init

# Add specific components
npx shadcn@latest add button
npx shadcn@latest add card
npx shadcn@latest add dialog
npx shadcn@latest add table
npx shadcn@latest add input
npx shadcn@latest add select
npx shadcn@latest add badge
```

**Import Pattern**:
```typescript
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Badge } from '@/components/ui/badge';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
```

**Example: Table with shadcn/ui**
```typescript
<Card>
  <CardHeader>
    <CardTitle>Classes</CardTitle>
  </CardHeader>
  <CardContent>
    <Table>
      <TableHeader>
        <TableRow>
          <TableHead>Name</TableHead>
          <TableHead>Status</TableHead>
          <TableHead className="text-right">Actions</TableHead>
        </TableRow>
      </TableHeader>
      <TableBody>
        {items.map((item) => (
          <TableRow key={item.id}>
            <TableCell>{item.name}</TableCell>
            <TableCell>
              <Badge variant={item.isActive ? 'default' : 'secondary'}>
                {item.isActive ? 'Active' : 'Inactive'}
              </Badge>
            </TableCell>
            <TableCell className="text-right">
              <Button variant="ghost" size="sm" onClick={() => handleEdit(item)}>
                Edit
              </Button>
            </TableCell>
          </TableRow>
        ))}
      </TableBody>
    </Table>
  </CardContent>
</Card>
```

**Example: Dialog with Form**
```typescript
<Dialog open={open} onOpenChange={setOpen}>
  <DialogContent className="sm:max-w-[425px]">
    <DialogHeader>
      <DialogTitle>Create Class</DialogTitle>
    </DialogHeader>
    <div className="grid gap-4 py-4">
      <div className="grid gap-2">
        <Label htmlFor="name">Name</Label>
        <Input
          id="name"
          value={formData.name}
          onChange={(e) => setFormData({...formData, name: e.target.value})}
        />
      </div>
      <div className="grid gap-2">
        <Label htmlFor="capacity">Capacity</Label>
        <Input
          id="capacity"
          type="number"
          value={formData.capacity}
          onChange={(e) => setFormData({...formData, capacity: parseInt(e.target.value)})}
        />
      </div>
    </div>
    <DialogFooter>
      <Button variant="outline" onClick={() => setOpen(false)}>Cancel</Button>
      <Button onClick={handleSubmit}>Create</Button>
    </DialogFooter>
  </DialogContent>
</Dialog>
```

## TypeScript Conventions

### 1. Type Safety

**Always use explicit types**:
```typescript
// ✅ Good
const [user, setUser] = useState<UserInfo | null>(null);
const [items, setItems] = useState<ClassDto[]>([]);

// ❌ Bad
const [user, setUser] = useState(null);
const [items, setItems] = useState([]);
```

**Use type imports**:
```typescript
// ✅ Good
import type { ClassDto, CreateClassDto } from '@nanokids/api-client';

// ❌ Avoid (imports runtime values unnecessarily)
import { ClassDto } from '@nanokids/api-client';
```

### 2. API Response Handling

**Always check success before accessing data**:
```typescript
// ✅ Good
const result = await api.classes.getClasses({...});

if (result.success && result.data) {
  setItems(result.data.items);
} else {
  setError(result.error || 'Failed to load items');
}

// ❌ Bad (can cause runtime errors)
const result = await api.classes.getClasses({...});
setItems(result.data.items); // data might be undefined!
```

### 3. Event Handler Types

```typescript
// Form events
const handleSubmit = async (e: FormEvent) => {
  e.preventDefault();
};

// Input changes
const handleChange = (e: ChangeEvent<HTMLInputElement>) => {
  setValue(e.target.value);
};

// Button clicks
const handleClick = (e: MouseEvent<HTMLButtonElement>) => {
  // ...
};
```

## File Organization

### Directory Structure Rules

```
src/
├── app/
│   ├── layout.tsx           # Root layout
│   ├── page.tsx             # Landing/redirect page
│   ├── globals.css          # Global styles
│   │
│   ├── login/               # Login feature
│   │   └── page.tsx
│   │
│   └── dashboard/           # Protected dashboard area
│       ├── layout.tsx       # Dashboard layout with AppLayout
│       ├── page.tsx         # Dashboard home
│       │
│       ├── students/        # Feature: student management
│       │   ├── page.tsx
│       │   └── [id]/
│       │       └── page.tsx
│       │
│       └── classes/         # Feature: class management
│           ├── page.tsx
│           └── [id]/
│               └── page.tsx
│
├── components/              # Shared components
│   ├── AppLayout.tsx        # Main layout with sidebar
│   ├── Header.tsx
│   └── Sidebar.tsx
│
└── lib/                     # Utilities
    └── api-utils.ts         # API helper functions
```

### Naming Conventions

| Type | Convention | Example |
|------|------------|---------|
| **Components** | PascalCase | `AppLayout.tsx`, `UserProfile.tsx` |
| **Pages** | Lowercase | `page.tsx`, `layout.tsx` |
| **Variables** | camelCase | `const userName = ''` |
| **Constants** | UPPER_SNAKE_CASE | `const API_BASE_URL = ''` |
| **Types/Interfaces** | PascalCase | `interface UserInfo {...}` |
| **Functions** | camelCase | `function handleSubmit() {...}` |

## Development Workflow

### Package Management

```bash
# Install dependencies (from frontend/ directory)
pnpm install

# Add package to specific app
pnpm add <package> --filter master-console
pnpm add @mui/material --filter tenant-app

# Add package to api-client
pnpm add <package> --filter @nanokids/api-client

# Remove package
pnpm remove <package> --filter <app-name>
```

### Running Apps

```bash
cd frontend

# Run both apps
pnpm dev

# Run specific app
pnpm dev --filter master-console  # Port 3001
pnpm dev --filter tenant-app      # Port 3002

# Build for production
pnpm build                         # Build all apps
pnpm build --filter tenant-app     # Build specific app
```

### Building API Client

When you modify the API client package:

```bash
cd frontend/packages/api-client
pnpm build

# Or from frontend root
pnpm build --filter @nanokids/api-client
```

## Common Tasks

### 1. Adding a New API Service

**Step 1**: Create service file (`packages/api-client/src/myservice.ts`)
```typescript
import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

export interface MyEntityDto {
  id: string;
  name: string;
}

export class MyService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  async getAll(): Promise<Result<PagedResult<MyEntityDto>>> {
    const { data } = await this.client.get<Result<PagedResult<MyEntityDto>>>('/api/myentity');
    return data;
  }
}
```

**Step 2**: Export from `index.ts`
```typescript
export { MyService } from './myservice';
export type { MyEntityDto } from './myservice';

// Add to NanoKidsApiClient
export class NanoKidsApiClient {
  public myService: MyService;
  
  constructor(config: ApiClientConfig) {
    // ...
    this.myService = new MyService(config);
  }
}
```

**Step 3**: Build api-client
```bash
pnpm build --filter @nanokids/api-client
```

### 2. Creating a New Page

**Step 1**: Create page file
```bash
# From app root
mkdir -p src/app/dashboard/myfeature
touch src/app/dashboard/myfeature/page.tsx
```

**Step 2**: Implement page
```typescript
'use client';

import { useEffect, useState } from 'react';
import { createApiClient } from '@nanokids/api-client';
import type { MyEntityDto } from '@nanokids/api-client';

export default function MyFeaturePage() {
  const [items, setItems] = useState<MyEntityDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Load data
  }, []);

  return (
    <div>
      <h2 className="text-3xl font-bold mb-6">My Feature</h2>
      {/* Content */}
    </div>
  );
}
```

**Step 3**: Add to navigation (`components/AppLayout.tsx`)
```typescript
const navigation = [
  // ...
  {
    name: 'My Feature',
    href: '/dashboard/myfeature',
    icon: <svg>...</svg>,
  },
];
```

### 3. Adding shadcn/ui Components

To add a new shadcn/ui component:

```bash
# From app directory
cd apps/tenant-app
npx shadcn@latest add button card input dialog

# Or from app directory
cd apps/master-console
npx shadcn@latest add button card input dialog
```

**Using in Components**:
```typescript
'use client';

import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Plus } from 'lucide-react';

export default function MyPage() {
  return (
    <Card>
      <CardHeader>
        <CardTitle>My Title</CardTitle>
      </CardHeader>
      <CardContent>
        <Button>
          <Plus className="mr-2 h-4 w-4" />
          Add Item
        </Button>
      </CardContent>
    </Card>
  );
}
```

## Error Handling

### API Error Pattern

```typescript
try {
  const api = createApiClient({
    getToken: () => localStorage.getItem('token'),
  });
  
  const result = await api.entity.create(data);
  
  if (result.success && result.data) {
    // Success
    router.push('/dashboard');
  } else {
    // Backend validation errors
    if (result.validationErrors) {
      setError(result.validationErrors.join('\n'));
    } else {
      setError(result.error || 'Operation failed');
    }
  }
} catch (err: any) {
  // Network or unexpected errors
  console.error('Unexpected error:', err);
  setError(err.error || 'An unexpected error occurred');
}
```

### Display Errors

```typescript
{error && (
  <div className="rounded-md bg-red-50 p-4 mb-4">
    <div className="flex">
      <div className="flex-shrink-0">
        <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20" fill="currentColor">
          <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z" clipRule="evenodd" />
        </svg>
      </div>
      <div className="ml-3">
        <p className="text-sm font-medium text-red-800">{error}</p>
      </div>
    </div>
  </div>
)}
```

## Performance Best Practices

### 1. Use Client Components Sparingly

```typescript
// ✅ Good: Only make interactive components client-side
// app/dashboard/page.tsx
import ServerStats from '@/components/ServerStats'; // Server component

export default function DashboardPage() {
  return (
    <div>
      <ServerStats />
      <ClientChart /> {/* Only this needs 'use client' */}
    </div>
  );
}

// components/ClientChart.tsx
'use client';
import { useState } from 'react';
// ...
```

### 2. Memoize Expensive Computations

```typescript
import { useMemo } from 'react';

const filteredItems = useMemo(() => {
  return items.filter(item => item.name.includes(searchTerm));
}, [items, searchTerm]);
```

### 3. Debounce Search Inputs (Optional)

For better UX, you can debounce search inputs, but it's not required:

```typescript
useEffect(() => {
  const timer = setTimeout(() => {
    loadItems();
  }, 300);
  
  return () => clearTimeout(timer);
}, [searchTerm]);
```

## Testing Checklist

When creating new pages, verify:

- [ ] Page loads without errors
- [ ] Authentication redirects work correctly
- [ ] API calls handle success and error states
- [ ] Loading states are displayed
- [ ] Forms validate input before submission
- [ ] Error messages are user-friendly
- [ ] Responsive design works on mobile (sm:, md:, lg:)
- [ ] Navigation links are active/highlighted correctly
- [ ] Logout clears localStorage and redirects
- [ ] TypeScript has no type errors (`pnpm build`)

## Common Issues & Solutions

### Issue: API Client types not found

**Solution**: Build the api-client package
```bash
cd frontend/packages/api-client
pnpm build
```

### Issue: Module not found '@/lib/...'

**Solution**: Check `tsconfig.json` has path aliases:
```json
{
  "compilerOptions": {
    "paths": {
      "@/*": ["./src/*"]
    }
  }
}
```

### Issue: shadcn/ui components not found

**Solution**: Install the specific component you need
```bash
cd apps/tenant-app
npx shadcn@latest add button card input dialog table badge
```

### Issue: Tenant ID not extracted in production

**Solution**: Ensure subdomain format is correct:
- Format: `<tenant>.domain.com` (need at least 3 parts)
- Example: `demo.nanokids.com` → tenant ID = "demo"

## Key Differences Between Apps

| Feature | master-console | tenant-app |
|---------|----------------|------------|
| **Port** | 3001 | 3002 |
| **Authentication** | Master identity | Tenant identity |
| **Multi-tenancy** | Not applicable | Subdomain-based |
| **Styling** | Tailwind + shadcn/ui | Tailwind + shadcn/ui |
| **Primary Color** | Indigo | Green |
| **API Token** | `localStorage.getItem('token')` | `localStorage.getItem('tenant_token')` |
| **User Storage** | `localStorage.getItem('user')` | `localStorage.getItem('tenant_user')` |
| **Base URL** | Static | Dynamic (subdomain-based) |

## Summary

This frontend architecture provides:

✅ **Type Safety**: Full TypeScript coverage with shared types  
✅ **Code Reuse**: Shared API client across applications  
✅ **Multi-tenancy**: Subdomain-based routing for tenant isolation  
✅ **Responsive Design**: Mobile-first approach with Tailwind  
✅ **Developer Experience**: Hot reload, pnpm workspaces, clear patterns  
✅ **Maintainability**: Clear separation of concerns, consistent patterns  

Follow these guidelines to ensure consistency, maintainability, and scalability across the NanoKids frontend applications.