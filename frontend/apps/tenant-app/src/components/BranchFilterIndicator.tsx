'use client';

import { useEffect, useState } from 'react';
import { Building2 } from 'lucide-react';
import { Badge } from '@/components/ui/badge';
import { useBranchContext } from '@/contexts/BranchContext';
import { useApiClient } from '@/lib/api-client';
import type { BranchDto } from '@nanokids/api-client';

/**
 * Displays an indicator showing which branches are currently being filtered.
 * Only shows when specific branches are selected (not "All Branches").
 */
export function BranchFilterIndicator() {
  const { selectedBranches, isAllBranchesSelected, hasMultipleBranches } = useBranchContext();
  const apiClient = useApiClient();
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadBranches();
  }, []);

  const loadBranches = async () => {
    try {
      const result = await apiClient.branches.getMyBranches();
      if (result.success && result.data) {
        setBranches(result.data);
      }
    } catch (err) {
      console.error('Failed to load branches:', err);
    } finally {
      setLoading(false);
    }
  };

  // Don't show if all branches are selected
  if (isAllBranchesSelected || loading) {
    return null;
  }

  const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
  
  if (actualSelectedBranches.length === 0) {
    return null;
  }

  const selectedBranchNames = branches
    .filter(b => actualSelectedBranches.includes(b.id))
    .map(b => b.name);

  return (
    <div className="flex items-center gap-2 p-3 bg-blue-50 border border-blue-200 rounded-lg">
      <Building2 className="h-4 w-4 text-blue-600" />
      <span className="text-sm text-blue-900 font-medium">
        {hasMultipleBranches ? 'Filtering by:' : 'Branch:'}
      </span>
      <div className="flex flex-wrap gap-1">
        {selectedBranchNames.map((name, index) => (
          <Badge key={index} variant="secondary" className="bg-blue-100 text-blue-800">
            {name}
          </Badge>
        ))}
      </div>
    </div>
  );
}
