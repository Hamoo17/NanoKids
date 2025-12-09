import { createMasterApiClient } from '@nanokids/api-client';
import { useRouter } from 'next/navigation';

/**
 * Get API client instance for master console with automatic token refresh.
 * This should be called within React components that use useRouter.
 */
export function useApi() {
  const router = useRouter();
  
  const api = createMasterApiClient(
    process.env.NEXT_PUBLIC_API_URL,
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
  return createMasterApiClient(
    process.env.NEXT_PUBLIC_API_URL,
    onLogout
  );
}
