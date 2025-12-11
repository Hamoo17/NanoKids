import { useRouter } from 'next/navigation';
import { useBranchContext } from '@/contexts/BranchContext';
import { getApiClient } from './api';

/**
 * Custom hook to get API client with tenant context and automatic token refresh.
 * Use this in React components.
 */
export function useApiClient() {
  const router = useRouter();
  const { getBranchHeader } = useBranchContext();
  
  return getApiClient(
    () => {
      router.push('/login');
    },
    getBranchHeader
  );
}
