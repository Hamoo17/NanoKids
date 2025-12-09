# Automatic Token Refresh

This document explains the automatic token refresh implementation for both Master Console and Tenant applications.

## Overview

The API client now automatically refreshes expired access tokens using refresh tokens, providing seamless authentication without requiring users to re-login when their access token expires.

## How It Works

1. **Login**: User logs in and receives both an access token (60 min expiry) and a refresh token (7 day expiry)
2. **Automatic Refresh**: When an API call returns 401 Unauthorized:
   - The client automatically calls the refresh endpoint with the current tokens
   - If successful, new tokens are stored and the original request is retried
   - If refresh fails, the user is redirected to login
3. **Token Storage**: Tokens are stored in `localStorage` and automatically retrieved for API calls

## Implementation

### API Client Configuration

The `@nanokids/api-client` package handles automatic token refresh through Axios interceptors:

```typescript
// Automatic retry on 401 with token refresh
this.client.interceptors.response.use(
  (response) => response,
  async (error) => {
    if (error.response?.status === 401 && !error.config._retry) {
      error.config._retry = true;
      const newToken = await this.refreshAccessToken();
      if (newToken) {
        error.config.headers.Authorization = `Bearer ${newToken}`;
        return this.client(error.config);
      }
    }
    return Promise.reject(error);
  }
);
```

### Master Console Usage

**Using the API Client**:
```typescript
import { getApiClient } from '@/lib/api';
import { useRouter } from 'next/navigation';

export default function MyPage() {
  const router = useRouter();
  
  // Create API client with automatic refresh
  const api = getApiClient(() => {
    // Redirect to login if refresh fails
    router.push('/login');
  });
  
  // Use API client normally - refresh happens automatically
  const result = await api.tenants.getTenantStats();
}
```

**What Gets Stored** (localStorage):
- `token` - Access token (JWT, 60 min expiry)
- `refreshToken` - Refresh token (7 days)
- `user` - User info

### Tenant App Usage

**Using the API Client**:
```typescript
import { useApiClient } from '@/lib/api-client';

export default function MyPage() {
  const apiClient = useApiClient(); // Includes automatic refresh + tenant context
  
  // Use API client normally - refresh happens automatically
  const result = await apiClient.classes.getClasses({...});
}
```

**What Gets Stored** (localStorage):
- `tenant_token` - Access token (JWT, 60 min expiry)
- `tenant_refreshToken` - Refresh token (7 days)
- `tenant_user` - User info
- `tenantId` - Tenant identifier for X-Tenant header

### Login Implementation

**Master Console** (`apps/master-console/src/app/login/page.tsx`):
```typescript
const result = await api.masterAuth.login({ email, password });

if (result.success && result.data) {
  // Store both tokens
  localStorage.setItem('token', result.data.token);
  localStorage.setItem('refreshToken', result.data.refreshToken);
  localStorage.setItem('user', JSON.stringify(result.data.user));
  router.push('/dashboard');
}
```

**Tenant App** (`apps/tenant-app/src/app/login/page.tsx`):
```typescript
const result = await api.tenantAuth.login({ email, password });

if (result.success && result.data) {
  // Store both tokens
  localStorage.setItem('tenant_token', result.data.token);
  localStorage.setItem('tenant_refreshToken', result.data.refreshToken);
  localStorage.setItem('tenant_user', JSON.stringify(result.data));
  localStorage.setItem('tenantId', tenantId);
  router.push('/dashboard');
}
```

## API Endpoints

### Master Users
- **Login**: `POST /api/master/auth/login`
  - Returns: `{ token, refreshToken, expiresAt, user }`
- **Refresh**: `POST /api/master/auth/refresh`
  - Body: `{ token, refreshToken }`
  - Returns: `{ token, refreshToken, expiresAt, user }`

### Tenant Users
- **Login**: `POST /api/tenant/tenantauth/login`
  - Headers: `X-Tenant: <tenant-id>`
  - Returns: `{ token, refreshToken, userId, email, fullName, roles, branchId, tenantId, tenantName }`
- **Refresh**: `POST /api/tenant/tenantauth/refresh`
  - Headers: `X-Tenant: <tenant-id>`
  - Body: `{ token, refreshToken }`
  - Returns: `{ token, refreshToken, userId, ... }`

## Security Features

1. **Token Rotation**: Each refresh generates a new refresh token and revokes the old one
2. **Expiration Tracking**: Refresh tokens expire after 7 days
3. **Revocation**: Old refresh tokens are marked as revoked in the database
4. **Audit Trail**: Tracks IP address, device info, and revocation details
5. **One-Time Use**: Refresh tokens can only be used once
6. **Database Storage**: Refresh tokens stored in database, not in JWT

## Token Lifecycle

```
User Login
  ↓
[Access Token: 60 min] + [Refresh Token: 7 days]
  ↓
User makes API calls (token auto-attached)
  ↓
Access Token Expires (after 60 min)
  ↓
API returns 401 Unauthorized
  ↓
Client automatically calls refresh endpoint
  ↓
[New Access Token: 60 min] + [New Refresh Token: 7 days]
  ↓
Old refresh token revoked
  ↓
Original API call retried with new token
  ↓
Success! User never sees authentication error
```

## Troubleshooting

### User Gets Logged Out Unexpectedly
- Check if refresh token expired (7 days)
- Check browser console for errors
- Verify tokens are being stored in localStorage

### Automatic Refresh Not Working
- Ensure `getRefreshToken` and `setTokens` callbacks are configured
- Check that `authType` is set correctly ('master' or 'tenant')
- Verify refresh endpoint is accessible

### Tokens Not Persisting
- Check localStorage permissions
- Verify token storage keys match between login and API client
- Check for localStorage clearing code

## Best Practices

1. **Never store refresh tokens in URL or query parameters**
2. **Clear tokens on logout**:
   ```typescript
   localStorage.removeItem('token');
   localStorage.removeItem('refreshToken');
   localStorage.removeItem('user');
   ```
3. **Use helper functions** (`getApiClient`, `useApiClient`) instead of creating clients manually
4. **Handle logout callback** to redirect users when refresh fails
5. **Test token expiration** by setting short expiration times in development

## Configuration

Token expiration is configured in `appsettings.json`:

```json
{
  "Jwt": {
    "ExpirationMinutes": 60  // Access token expiry
  }
}
```

Refresh token expiry is set in the authentication services (currently 7 days).

## Migration Guide

If you have existing code using the old API client:

**Before**:
```typescript
const api = createApiClient({
  getToken: () => localStorage.getItem('token'),
});
```

**After** (Master Console):
```typescript
import { getApiClient } from '@/lib/api';
const api = getApiClient(() => router.push('/login'));
```

**After** (Tenant App):
```typescript
import { useApiClient } from '@/lib/api-client';
const api = useApiClient();
```

The new approach automatically handles token refresh without any changes to your API call code!
