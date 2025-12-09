import { createTenantApiClient } from '@nanokids/api-client';
import { useRouter } from 'next/navigation';

/**
 * Get tenant ID from subdomain or localStorage.
 * Format: tenant.domain.com -> "tenant"
 */
export function getTenantId(): string | null {
  if (typeof window === 'undefined') return null;
  
  const hostname = window.location.hostname;
  
  // Localhost: use from localStorage
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return localStorage.getItem('tenantId');
  }
  
  // Production: extract from subdomain
  const parts = hostname.split('.');
  if (parts.length >= 3) {
    return parts[0]; // First part is tenant ID
  }
  
  return null;
}

/**
 * Get API base URL based on environment.
 * Localhost: use env variable
 * Production: construct from subdomain
 */
export function getApiBaseUrl(): string {
  if (typeof window === 'undefined') {
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }
  
  const hostname = window.location.hostname;
  
  // Localhost: use environment variable
  if (hostname === 'localhost' || hostname === '127.0.0.1') {
    return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072';
  }
  
  // Production: construct API URL from subdomain
  // tenant.nanokids.com -> tenant.api.nanokids.com
  const parts = hostname.split('.');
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
  
  const api = createTenantApiClient(
    getApiBaseUrl(),
    getTenantId() || undefined,
    () => {
      // Redirect to login on authentication failure
      router.push('/login');
    }
  );
  
  return api;
}

/**
 * Get API client instance for server-side or non-React contexts.
 * Pass a custom logout handler.
 */
export function getApiClient(onLogout?: () => void) {
  return createTenantApiClient(
    getApiBaseUrl(),
    getTenantId() || undefined,
    onLogout
  );
}
