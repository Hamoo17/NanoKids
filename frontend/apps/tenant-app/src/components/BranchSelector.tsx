'use client';

import { useEffect, useState } from 'react';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { Building2 } from 'lucide-react';
import { useApiClient } from '@/lib/api-client';
import type { BranchDto } from '@nanokids/api-client';

interface BranchSelectorProps {
  onBranchChange?: (branchId: string | null) => void;
}

export function BranchSelector({ onBranchChange }: BranchSelectorProps) {
  const apiClient = useApiClient();
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [selectedBranch, setSelectedBranch] = useState<string>('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    loadBranches();
  }, []);

  const loadBranches = async () => {
    try {
      setLoading(true);
      setError('');

      const result = await apiClient.branches.getMyBranches();

      if (result.success && result.data) {
        setBranches(result.data);

        // Get user from localStorage to check if they have a default branch
        const userStr = localStorage.getItem('tenant_user');
        if (userStr) {
          const user = JSON.parse(userStr);
          
          // If user has a branchId, select it by default
          if (user.branchId) {
            setSelectedBranch(user.branchId);
            localStorage.setItem('selected_branch_id', user.branchId);
          } else if (result.data.length > 0) {
            // If user is tenant admin (no branchId), select first branch or "all"
            const firstBranchId = result.data[0].id;
            setSelectedBranch(firstBranchId);
            localStorage.setItem('selected_branch_id', firstBranchId);
          }
        } else if (result.data.length > 0) {
          // Fallback: select first branch
          const firstBranchId = result.data[0].id;
          setSelectedBranch(firstBranchId);
          localStorage.setItem('selected_branch_id', firstBranchId);
        }
      } else {
        setError(result.error || 'Failed to load branches');
      }
    } catch (err: any) {
      console.error('Failed to load branches:', err);
      setError('An unexpected error occurred');
    } finally {
      setLoading(false);
    }
  };

  const handleBranchChange = (value: string) => {
    setSelectedBranch(value);
    localStorage.setItem('selected_branch_id', value);
    onBranchChange?.(value);
  };

  if (loading) {
    return (
      <div className="flex items-center gap-2 text-sm text-gray-600">
        <Building2 className="h-4 w-4" />
        <span>Loading...</span>
      </div>
    );
  }

  if (error) {
    return (
      <div className="flex items-center gap-2 text-sm text-red-600">
        <Building2 className="h-4 w-4" />
        <span className="text-xs">{error}</span>
      </div>
    );
  }

  if (branches.length === 0) {
    return null;
  }

  // If user has only one branch, show it as static text
  if (branches.length === 1) {
    return (
      <div className="flex items-center gap-2 text-sm text-gray-700">
        <Building2 className="h-4 w-4" />
        <span className="font-medium">{branches[0].name}</span>
      </div>
    );
  }

  return (
    <div className="flex items-center gap-2">
      <Building2 className="h-4 w-4 text-gray-600" />
      <Select value={selectedBranch} onValueChange={handleBranchChange}>
        <SelectTrigger className="w-[200px] h-9">
          <SelectValue placeholder="Select branch" />
        </SelectTrigger>
        <SelectContent>
          {branches.map((branch) => (
            <SelectItem key={branch.id} value={branch.id}>
              {branch.name}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
    </div>
  );
}
