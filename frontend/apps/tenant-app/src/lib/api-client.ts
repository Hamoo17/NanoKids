import { createApiClient } from '@nanokids/api-client';
import { getApiBaseUrl } from './api-utils';

/**
 * Custom hook to get API client with tenant context
 */
export function useApiClient() {
  const baseURL = getApiBaseUrl();
  
  return createApiClient({
    baseURL,
    getToken: () => localStorage.getItem('tenant_token'),
    getTenantId: () => localStorage.getItem('tenant_id'),
  });
}
