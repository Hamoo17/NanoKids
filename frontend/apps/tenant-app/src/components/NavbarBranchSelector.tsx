'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { Building2, ChevronDown } from 'lucide-react';
import { Button } from '@/components/ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuCheckboxItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu';
import { Badge } from '@/components/ui/badge';
import { useApiClient } from '@/lib/api-client';
import { useBranchContext } from '@/contexts/BranchContext';
import type { BranchDto } from '@nanokids/api-client';

export function NavbarBranchSelector() {
  const router = useRouter();
  const apiClient = useApiClient();
  const {
    selectedBranches,
    isAllBranchesSelected,
    toggleBranch,
  } = useBranchContext();

  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [open, setOpen] = useState(false);
  const [refreshTimer, setRefreshTimer] = useState<NodeJS.Timeout | null>(null);

  useEffect(() => {
    loadBranches();
  }, []);

  // Cleanup timer on unmount
  useEffect(() => {
    return () => {
      if (refreshTimer) {
        clearTimeout(refreshTimer);
      }
    };
  }, [refreshTimer]);

  const handleBranchToggle = (branchId: string) => {
    toggleBranch(branchId);
    
    // Clear existing timer
    if (refreshTimer) {
      clearTimeout(refreshTimer);
    }
    
    // Set new timer to refresh after 2 seconds
    const timer = setTimeout(() => {
      console.log('[NavbarBranchSelector] Refreshing page data after branch selection');
      router.refresh();
    }, 2000);
    
    setRefreshTimer(timer);
  };

  const loadBranches = async () => {
    try {
      setLoading(true);
      setError('');

      const result = await apiClient.branches.getMyBranches();

      if (result.success && result.data) {
        setBranches(result.data);

        // Auto-select "All" if no selection exists
        if (selectedBranches.length === 0) {
          toggleBranch('__all__');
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
        <span className="text-xs">Error</span>
      </div>
    );
  }

  if (branches.length === 0) {
    return null;
  }

  // If user has only one branch, show it as static text
  if (branches.length === 1) {
    return (
      <div className="flex items-center gap-2 px-3 py-2 text-sm text-gray-700 bg-gray-100 rounded-lg">
        <Building2 className="h-4 w-4" />
        <span className="font-medium">{branches[0].name}</span>
      </div>
    );
  }

  const selectedCount = isAllBranchesSelected 
    ? branches.length 
    : selectedBranches.filter(id => id !== '__all__').length;

  const displayText = isAllBranchesSelected
    ? 'All Branches'
    : selectedCount === 1
    ? branches.find(b => b.id === selectedBranches[0])?.name || 'Select'
    : `${selectedCount} Branches`;

  return (
    <DropdownMenu open={open} onOpenChange={setOpen}>
      <DropdownMenuTrigger asChild>
        <Button
          variant="outline"
          className="flex items-center gap-2 h-9 min-w-[180px] justify-between"
        >
          <div className="flex items-center gap-2">
            <Building2 className="h-4 w-4 text-gray-600" />
            <span className="font-medium text-sm truncate max-w-[120px]">
              {displayText}
            </span>
          </div>
          {selectedCount > 0 && !isAllBranchesSelected && (
            <Badge variant="secondary" className="ml-1 px-1.5 py-0.5 text-xs">
              {selectedCount}
            </Badge>
          )}
          <ChevronDown className="h-4 w-4 text-gray-400 ml-1" />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-[240px]">
        <div className="px-2 py-1.5 text-sm font-semibold text-gray-700">
          Select Branches
        </div>
        <DropdownMenuSeparator />
        
        {/* All Branches Option */}
        <DropdownMenuCheckboxItem
          checked={isAllBranchesSelected}
          onCheckedChange={() => handleBranchToggle('__all__')}
          className="font-medium"
        >
          All Branches
        </DropdownMenuCheckboxItem>

        <DropdownMenuSeparator />

        {/* Individual Branch Options */}
        {branches.map((branch) => {
          const isSelected = !isAllBranchesSelected && selectedBranches.includes(branch.id);
          return (
            <DropdownMenuCheckboxItem
              key={branch.id}
              checked={isSelected}
              onCheckedChange={() => handleBranchToggle(branch.id)}
            >
              <span className="truncate">{branch.name}</span>
            </DropdownMenuCheckboxItem>
          );
        })}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
