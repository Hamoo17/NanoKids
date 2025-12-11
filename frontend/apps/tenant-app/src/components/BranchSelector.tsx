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
import { useBranchContext } from '@/contexts/BranchContext';
import type { BranchDto } from '@nanokids/api-client';

interface BranchSelectorProps {
  value?: string;
  onChange?: (branchId: string) => void;
  onBranchChange?: (branchId: string | null) => void;
  allowAll?: boolean;
  placeholder?: string;
  className?: string;
  filterBySelected?: boolean; // Only show branches selected in context
}

export function BranchSelector({ 
  value, 
  onChange, 
  onBranchChange, 
  allowAll = false, 
  placeholder = 'Select branch',
  className,
  filterBySelected = false
}: BranchSelectorProps) {
  const apiClient = useApiClient();
  const { selectedBranches, isAllBranchesSelected, setTotalBranchesAvailable } = useBranchContext();
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [selectedBranch, setSelectedBranch] = useState<string>('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    loadBranches();
  }, []);

  useEffect(() => {
    if (value !== undefined && value !== '') {
      setSelectedBranch(value);
    }
  }, [value]);

  // Re-filter branches when selectedBranches or filterBySelected changes
  useEffect(() => {
    const applyFilter = async () => {
      try {
        const result = await apiClient.branches.getMyBranches();

        if (result.success && result.data) {
          let filteredBranches = result.data;
          
          // Filter branches if filterBySelected is true and specific branches are selected
          if (filterBySelected && !isAllBranchesSelected) {
            const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
            if (actualSelectedBranches.length > 0) {
              filteredBranches = result.data.filter(b => actualSelectedBranches.includes(b.id));
            }
          }
          
          setBranches(filteredBranches);
        }
      } catch (err: any) {
        console.error('Failed to filter branches:', err);
      }
    };

    if (filterBySelected) {
      applyFilter();
    }
  }, [filterBySelected, isAllBranchesSelected, selectedBranches]);

  const loadBranches = async () => {
    try {
      setLoading(true);
      setError('');

      const result = await apiClient.branches.getMyBranches();

      if (result.success && result.data) {
        // Set total branches available in context
        setTotalBranchesAvailable(result.data.length);
        
        let filteredBranches = result.data;
        
        // Filter branches if filterBySelected is true and specific branches are selected
        if (filterBySelected && !isAllBranchesSelected) {
          const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
          if (actualSelectedBranches.length > 0) {
            filteredBranches = result.data.filter(b => actualSelectedBranches.includes(b.id));
          }
        }
        
        setBranches(filteredBranches);

        // Only auto-select if value is not provided (uncontrolled mode)
        if (value === undefined || value === '') {
          // Get user from localStorage to check if they have a default branch
          const userStr = localStorage.getItem('tenant_user');
          let autoSelectedBranchId: string | null = null;
          
          if (userStr) {
            const user = JSON.parse(userStr);
            
            // If user has a branchId, select it by default
            if (user.branchId) {
              autoSelectedBranchId = user.branchId;
            } else if (filteredBranches.length > 0) {
              // If user is tenant admin (no branchId), select first branch
              autoSelectedBranchId = filteredBranches[0].id;
            }
          } else if (filteredBranches.length > 0) {
            // Fallback: select first branch
            autoSelectedBranchId = filteredBranches[0].id;
          }

          if (autoSelectedBranchId) {
            setSelectedBranch(autoSelectedBranchId);
            localStorage.setItem('selected_branch_id', autoSelectedBranchId);
            // Notify parent component of auto-selection
            onChange?.(autoSelectedBranchId);
            onBranchChange?.(autoSelectedBranchId);
          }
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

  const handleBranchChange = (newValue: string) => {
    setSelectedBranch(newValue);
    
    // Only update localStorage if not controlled by parent
    if (value === undefined) {
      localStorage.setItem('selected_branch_id', newValue);
    }
    
    // Call both callbacks for backward compatibility
    onChange?.(newValue);
    onBranchChange?.(newValue);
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

  const selectValue = selectedBranch || (allowAll ? '__all__' : undefined);

  return (
    <div className="flex items-center gap-2">
      {!className && <Building2 className="h-4 w-4 text-gray-600" />}
      <Select value={selectValue} onValueChange={handleBranchChange}>
        <SelectTrigger className={className || "w-[200px] h-9"}>
          <SelectValue placeholder={placeholder} />
        </SelectTrigger>
        <SelectContent>
          {allowAll && (
            <SelectItem value="__all__">All Branches</SelectItem>
          )}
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
