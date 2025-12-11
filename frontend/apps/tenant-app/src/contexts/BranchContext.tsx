'use client';

import { createContext, useContext, useState, useEffect, ReactNode } from 'react';

interface BranchContextType {
  selectedBranches: string[];
  setSelectedBranches: (branches: string[]) => void;
  isAllBranchesSelected: boolean;
  hasMultipleBranches: boolean; // True when 2+ branches available OR 2+ branches selected
  totalBranchesAvailable: number; // Total branches user has access to
  setTotalBranchesAvailable: (count: number) => void;
  toggleBranch: (branchId: string) => void;
  selectAllBranches: () => void;
  clearSelection: () => void;
  getBranchHeader: () => string | undefined;
}

const BranchContext = createContext<BranchContextType | undefined>(undefined);

const STORAGE_KEY = 'selected_branch_ids';

export function BranchProvider({ children }: { children: ReactNode }) {
  const [selectedBranches, setSelectedBranchesState] = useState<string[]>(() => {
    // Initialize from localStorage
    if (typeof window !== 'undefined') {
      const stored = localStorage.getItem(STORAGE_KEY);
      if (stored) {
        try {
          return JSON.parse(stored);
        } catch {
          return ['__all__']; // Default to All Branches
        }
      }
    }
    return ['__all__']; // Default to All Branches
  });

  const [totalBranchesAvailable, setTotalBranchesAvailable] = useState(0);

  // Persist to localStorage whenever selection changes
  useEffect(() => {
    if (selectedBranches.length > 0) {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(selectedBranches));
    } else {
      // If empty, set to All Branches by default
      localStorage.setItem(STORAGE_KEY, JSON.stringify(['__all__']));
    }
  }, [selectedBranches]);

  const setSelectedBranches = (branches: string[]) => {
    setSelectedBranchesState(branches);
  };

  const isAllBranchesSelected = selectedBranches.length === 0 || selectedBranches.includes('__all__');
  
  // Check if multiple branches are selected (All branches OR more than 1 specific branch)
  // OR if user has 2+ branches available (even if only 1 is selected)
  const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
  const hasMultipleBranches = isAllBranchesSelected || actualSelectedBranches.length > 1 || totalBranchesAvailable > 1;

  const toggleBranch = (branchId: string) => {
    if (branchId === '__all__') {
      // Toggle "All" - if already selected, clear, otherwise select all
      if (isAllBranchesSelected) {
        setSelectedBranchesState([]);
      } else {
        setSelectedBranchesState(['__all__']);
      }
    } else {
      // Toggle individual branch
      setSelectedBranchesState((prev) => {
        // If "All" was selected, start fresh with this branch
        if (prev.includes('__all__') || prev.length === 0) {
          return [branchId];
        }
        
        // Toggle the branch
        if (prev.includes(branchId)) {
          const filtered = prev.filter(id => id !== branchId);
          // If no branches selected, select all
          return filtered.length === 0 ? ['__all__'] : filtered;
        } else {
          return [...prev, branchId];
        }
      });
    }
  };

  const selectAllBranches = () => {
    setSelectedBranches(['__all__']);
  };

  const clearSelection = () => {
    setSelectedBranches([]);
  };

  /**
   * Get the X-Branch header value for API requests.
   * Returns undefined for "All branches", otherwise comma-separated branch IDs.
   */
  const getBranchHeader = (): string | undefined => {
    if (isAllBranchesSelected) {
      console.log('[BranchContext] All branches selected - no X-Branch header');
      return undefined; // No header = all branches
    }
    
    // Filter out '__all__' and return only actual branch IDs
    const actualBranchIds = selectedBranches.filter(id => id !== '__all__');
    
    if (actualBranchIds.length === 0) {
      console.log('[BranchContext] No specific branches selected - no X-Branch header');
      return undefined;
    }
    
    const headerValue = actualBranchIds.join(',');
    console.log('[BranchContext] Selected branches for header:', headerValue);
    return headerValue;
  };

  return (
    <BranchContext.Provider
      value={{
        selectedBranches,
        setSelectedBranches,
        isAllBranchesSelected,
        hasMultipleBranches,
        totalBranchesAvailable,
        setTotalBranchesAvailable,
        toggleBranch,
        selectAllBranches,
        clearSelection,
        getBranchHeader,
      }}
    >
      {children}
    </BranchContext.Provider>
  );
}

export function useBranchContext() {
  const context = useContext(BranchContext);
  if (!context) {
    throw new Error('useBranchContext must be used within BranchProvider');
  }
  return context;
}
