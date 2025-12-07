# Dynamic API URL Configuration

## Implementation Summary

### Architecture

The system now supports **dynamic API base URL construction** based on the application subdomain:

#### Master Console (Port 3001)
- **URL Pattern**: `console.nanokids.com` or `localhost:3001`
- **API URL**: `api.nanokids.com` (direct, no tenant prefix)
- **Purpose**: Master admin interface for SuperAdmin/CustomerServices
- **Configuration**: Uses static `NEXT_PUBLIC_API_URL` from `.env.local`

#### Tenant App (Port 3002)
- **URL Pattern**: `{tenant}.nanokids.com` (e.g., `demo.nanokids.com`)
- **API URL**: `{tenant}.api.nanokids.com` (e.g., `demo.api.nanokids.com`)
- **Purpose**: Tenant-specific kindergarten management interface
- **Configuration**: Dynamically builds URL from subdomain

---

## How It Works

### Tenant App - Dynamic URL Construction

```typescript
// frontend/apps/tenant-app/src/lib/api-utils.ts

export function getApiBaseUrl(): string {
  const hostname = window.location.hostname;
  
  // Development: localhost -> use env variable
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return 'http://localhost:5072';
  }

  // Production: Extract tenant from subdomain
  const parts = hostname.split('.');
  // demo.nanokids.com -> ['demo', 'nanokids', 'com']
  
  const tenantId = parts[0];           // 'demo'
  const domain = parts.slice(1).join('.'); // 'nanokids.com'
  
  // Build: demo.api.nanokids.com
  return `https://${tenantId}.api.${domain}`;
}
```

### Usage in Login

```typescript
// Auto-detect tenant from subdomain
const subdomainTenant = getTenantIdFromSubdomain();

// Create API client with dynamic URL
const baseURL = getApiBaseUrl();
const api = createApiClient({
  baseURL,              // demo.api.nanokids.com
  tenantId: tenantId,   // demo
});
```

---

## Environment Configuration

### Master Console `.env.local`
```env
NEXT_PUBLIC_API_URL=http://localhost:5072
# OR in production:
# NEXT_PUBLIC_API_URL=https://api.nanokids.com
```

### Tenant App `.env.local`
```env
NEXT_PUBLIC_API_URL=http://localhost:5072
# Fallback for development only
# Production URLs are built dynamically from subdomain
```

---

## URL Examples

### Development (localhost)

| App | Frontend URL | Backend API URL |
|-----|-------------|-----------------|
| Master Console | http://localhost:3001 | http://localhost:5072 |
| Tenant App | http://localhost:3002 | http://localhost:5072 |

### Production

| App | Frontend URL | Backend API URL |
|-----|-------------|-----------------|
| Master Console | https://console.nanokids.com | https://api.nanokids.com |
| Tenant App (Demo) | https://demo.nanokids.com | https://demo.api.nanokids.com |
| Tenant App (HappyKids) | https://happykids.nanokids.com | https://happykids.api.nanokids.com |

---

## Features

### Automatic Tenant Detection
- **Subdomain Parsing**: Extracts tenant ID from URL
- **Auto-populate**: Tenant ID field auto-filled if subdomain detected
- **Conditional UI**: Hides tenant ID input when detected from URL
- **Fallback**: Manual input still available for localhost

### API Client Configuration
```typescript
// Updated createApiClient signature
createApiClient(config?: {
  baseURL?: string;          // Override base URL
  tenantId?: string;         // Static tenant ID
  getToken?: () => string;   // Token getter
  getTenantId?: () => string; // Dynamic tenant getter
})
```

---

## Backend Requirements

### DNS Configuration
```
api.nanokids.com              -> Backend Server (Master APIs)
*.api.nanokids.com            -> Backend Server (Tenant APIs)

demo.api.nanokids.com         -> Backend (resolves tenant from subdomain)
happykids.api.nanokids.com    -> Backend (resolves tenant from subdomain)
```

### Backend Tenant Resolution
The backend uses Finbuckle.MultiTenant with multiple strategies:

```csharp
builder.Services.AddMultiTenant<AppTenantInfo>()
    .WithHostStrategy("__tenant__.api.*")  // demo.api.nanokids.com
    .WithHeaderStrategy("X-Tenant")        // X-Tenant: demo
    .WithClaimStrategy("tenant_id");       // JWT claim
```

---

## Testing

### Localhost Testing
1. **Master Console**: http://localhost:3001
   - Uses `http://localhost:5072` directly
   
2. **Tenant App**: http://localhost:3002
   - Enter tenant ID manually: `demo`
   - Uses `http://localhost:5072` with `X-Tenant: demo` header

### Production Testing (with DNS)
1. **Master Console**: https://console.nanokids.com
   - Calls `https://api.nanokids.com`
   
2. **Tenant App**: https://demo.nanokids.com
   - Automatically detects `demo` from subdomain
   - Calls `https://demo.api.nanokids.com`
   - No manual tenant ID input required

---

## Migration Checklist

- [x] Created `api-utils.ts` with URL building functions
- [x] Updated `createApiClient` to accept `baseURL` and `tenantId`
- [x] Modified login page to detect subdomain
- [x] Hidden tenant ID input when subdomain detected
- [x] Updated dashboard and AppLayout to use dynamic URLs
- [x] Rebuilt api-client package
- [x] Tested with both apps

---

## Notes

- **Security**: HTTPS enforced in production for `*.api.domain.com`
- **CORS**: Backend must allow requests from `*.nanokids.com`
- **SSL**: Wildcard certificate required for `*.api.nanokids.com`
- **Fallback**: Development always uses localhost:5072
- **Headers**: `X-Tenant` header still sent for redundancy
