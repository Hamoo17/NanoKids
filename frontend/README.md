# NanoKids Frontend

Multi-tenant SaaS frontend built with Next.js 15, TypeScript, and TailwindCSS.

## Project Structure

```
frontend/
├── apps/
│   ├── master-console/     # console.nanokids.com - Master admin dashboard (port 3001)
│   ├── tenant/             # {tenant}.nanokids.com - Tenant dashboards (port 3002)
│   └── landing/            # nanokids.com - Marketing website (port 3000)
│
├── packages/
│   ├── api-client/         # TypeScript API client for backend
│   ├── ui/                 # Shared UI components (shadcn/ui)
│   └── auth/               # Authentication utilities
│
├── package.json
└── pnpm-workspace.yaml
```

## Prerequisites

- Node.js >= 18.0.0
- pnpm >= 8.0.0

## Installation

```bash
# Install pnpm globally if not already installed
npm install -g pnpm

# Install all dependencies
pnpm install
```

## Development

```bash
# Run master console
pnpm dev:console     # http://localhost:3001

# Run tenant dashboard
pnpm dev:tenant      # http://localhost:3002

# Run landing page
pnpm dev:landing     # http://localhost:3000

# Run all apps simultaneously
pnpm dev:all
```

## Build

```bash
# Build specific app
pnpm build:console
pnpm build:tenant
pnpm build:landing

# Build all apps
pnpm build:all
```

## Apps

### Master Console (`@nanokids/console`)
- **URL**: console.nanokids.com (http://localhost:3001 in dev)
- **Purpose**: SuperAdmin dashboard for managing tenants and master users
- **Routes**:
  - `/login` - Master admin login
  - `/dashboard` - Overview statistics
  - `/tenants` - Tenant management (CRUD)
  - `/users` - Master user management
  - `/settings` - System settings

### Tenant Dashboard (`@nanokids/tenant`)
- **URL**: {tenant}.nanokids.com (http://localhost:3002 in dev)
- **Purpose**: Tenant-specific dashboard for managing branches, students, staff
- **Routes**:
  - `/login` - Tenant user login
  - `/dashboard` - Tenant overview
  - `/students` - Student management
  - `/staff` - Staff management
  - `/branches` - Branch management
  - `/settings` - Tenant settings

### Landing Page (`@nanokids/landing`)
- **URL**: nanokids.com (http://localhost:3000 in dev)
- **Purpose**: Public marketing website
- **Sections**:
  - Hero section
  - Features
  - Pricing
  - Testimonials
  - Contact form

## Packages

### @nanokids/api-client
TypeScript API client with full type safety for backend endpoints.

**Features**:
- Axios-based HTTP client
- Request/response interceptors
- Automatic JWT token injection
- Tenant context management (X-Tenant header)
- Comprehensive error handling

See [packages/api-client/README.md](packages/api-client/README.md) for detailed usage.

### @nanokids/ui (Coming Soon)
Shared UI components built with shadcn/ui and TailwindCSS.

### @nanokids/auth (Coming Soon)
Authentication utilities and React hooks.

## Environment Variables

Create `.env.local` in each app directory:

### Master Console
```env
NEXT_PUBLIC_API_URL=http://localhost:5072
NEXT_PUBLIC_APP_NAME=NanoKids Console
```

### Tenant Dashboard
```env
NEXT_PUBLIC_API_URL=http://localhost:5072
NEXT_PUBLIC_APP_NAME=NanoKids Dashboard
```

## API Backend

The backend API must be running for the frontend to work:

```bash
cd ../NanoKids
dotnet run --project NanoKids/NanoKids.Api.csproj
```

**Backend URL**: http://localhost:5072
**Swagger UI**: http://localhost:5072/swagger

## Default Credentials

### Master Admin
- **Email**: admin@nanokids.com
- **Password**: Admin@123
- **Role**: SuperAdmin

### Demo Tenants

**Demo Kindergarten** (identifier: `demo`)
- **Email**: admin@demo.nanokids.com
- **Password**: Admin@123

**Happy Kids Nursery** (identifier: `happykids`)
- **Email**: admin@happykids.nanokids.com
- **Password**: Admin@123

## Technology Stack

- **Framework**: Next.js 15 (App Router)
- **Language**: TypeScript
- **Styling**: TailwindCSS
- **UI Components**: shadcn/ui (planned)
- **HTTP Client**: Axios
- **State Management**: React Query (planned)
- **Forms**: React Hook Form + Zod (planned)
- **Package Manager**: pnpm (workspaces)

## Scripts

```bash
# Development
pnpm dev:landing        # Start landing page
pnpm dev:console        # Start master console
pnpm dev:tenant         # Start tenant dashboard
pnpm dev:all            # Start all apps in parallel

# Build
pnpm build:landing
pnpm build:console
pnpm build:tenant
pnpm build:all

# Lint
pnpm lint

# Clean
pnpm clean              # Remove node_modules and build artifacts
```

## Subdomain Strategy

### Local Development
Use hosts file to simulate subdomains:
```
127.0.0.1  nanokids.local
127.0.0.1  console.nanokids.local
127.0.0.1  demo.nanokids.local
127.0.0.1  happykids.nanokids.local
```

### Production
- `nanokids.com` → Landing page
- `console.nanokids.com` → Master console
- `{tenant}.nanokids.com` → Tenant dashboard

## License

Proprietary - NanoKids SaaS Platform
