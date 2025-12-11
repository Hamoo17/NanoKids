import { createApiClient, type ApiClientConfig } from '@nanokids/api-client';
import { useRouter } from 'next/navigation';

/**
 * Get tenant ID from subdomain or localStorage.
 * Format: tenant.domain.com -> "tenant" OR tenant.localhost -> "tenant"
 */
export function getTenantId(): string | null {
  if (typeof window === 'undefined') return null;
  
  const hostname = window.location.hostname;
  
  // Check if using plain localhost without subdomain
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return localStorage.getItem('tenantId');
  }
  
  // Extract subdomain (works for both localhost and production)
  // tenant.localhost -> "tenant"
  // tenant.nanokids.online -> "tenant"
  const parts = hostname.split('.');
  if (parts.length >= 2) {
    // Check if last part is 'localhost' or a TLD
    const lastPart = parts[parts.length - 1];
    if (lastPart === 'localhost' || parts.length >= 3) {
      return parts[0]; // First part is tenant ID
    }
  }
  
  return localStorage.getItem('tenantId');
}

/**
 * Get API base URL based on environment.
 * Localhost: use env variable (supports tenant.localhost)
 * Production: construct from subdomain
 */
export function getApiBaseUrl(): string {
  if (typeof window === 'undefined') {
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }
  
  const hostname = window.location.hostname;
  
  // Plain localhost without subdomain
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }
  
  // Check if using localhost with subdomain (tenant.localhost)
  const parts = hostname.split('.');
  if (parts[parts.length - 1] === 'localhost') {
    // Development with subdomain: tenant.localhost -> use env variable
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }
  
  // Production: construct API URL from subdomain
  // tenant.nanokids.online -> tenant.api.nanokids.online
  if (parts.length >= 3) {
    const tenantId = parts[0];
    const domain = parts.slice(1).join('.');
    return `https://${tenantId}.api.${domain}`;
  }
  
  return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
}

/**
 * Get API client instance for tenant app with automatic token refresh.
 * This should be called within React components that use useRouter.
 */
export function useApi() {
  const router = useRouter();
  
  const config: ApiClientConfig = {
    baseURL: getApiBaseUrl(),
    authType: 'tenant',
    getToken: () => {
      if (typeof window !== 'undefined') {
        return localStorage.getItem('tenant_token');
      }
      return null;
    },
    getRefreshToken: () => {
      if (typeof window !== 'undefined') {
        return localStorage.getItem('tenant_refreshToken');
      }
      return null;
    },
    setTokens: (token: string, refreshToken: string) => {
      if (typeof window !== 'undefined') {
        localStorage.setItem('tenant_token', token);
        localStorage.setItem('tenant_refreshToken', refreshToken);
      }
    },
    getTenantId: () => getTenantId(),
    onUnauthorized: () => {
      if (typeof window !== 'undefined') {
        localStorage.removeItem('tenant_token');
        localStorage.removeItem('tenant_refreshToken');
        localStorage.removeItem('tenant_user');
        localStorage.removeItem('tenantId');
      }
      router.push('/login');
    }
  };
  
  return createApiClient(config);
}

/**
 * Get API client instance for server-side or non-React contexts.
 * Pass a custom logout handler and optional branch IDs getter.
 */
export function getApiClient(onLogout?: () => void, getBranchIds?: () => string | undefined) {
  const config: ApiClientConfig = {
    baseURL: getApiBaseUrl(),
    authType: 'tenant',
    getToken: () => {
      if (typeof window !== 'undefined') {
        return localStorage.getItem('tenant_token');
      }
      return null;
    },
    getRefreshToken: () => {
      if (typeof window !== 'undefined') {
        return localStorage.getItem('tenant_refreshToken');
      }
      return null;
    },
    setTokens: (token: string, refreshToken: string) => {
      if (typeof window !== 'undefined') {
        localStorage.setItem('tenant_token', token);
        localStorage.setItem('tenant_refreshToken', refreshToken);
      }
    },
    getTenantId: () => getTenantId(),
    getBranchIds: getBranchIds,
    onUnauthorized: () => {
      if (typeof window !== 'undefined') {
        localStorage.removeItem('tenant_token');
        localStorage.removeItem('tenant_refreshToken');
        localStorage.removeItem('tenant_user');
        localStorage.removeItem('tenantId');
      }
      onLogout?.();
    }
  };

  return createApiClient(config);
}
