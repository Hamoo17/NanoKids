'use client';

import { useEffect, useState } from 'react';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { useApiClient } from '@/lib/api-client';
import type { RoleDto } from '@nanokids/api-client';

interface RoleSelectorProps {
  value: string;
  onChange: (value: string) => void;
  branchId?: string;
  placeholder?: string;
  className?: string;
}

export function RoleSelector({ value, onChange, branchId, placeholder = 'Select Role', className }: RoleSelectorProps) {
  const [roles, setRoles] = useState<RoleDto[]>([]);
  const [loading, setLoading] = useState(true);
  const apiClient = useApiClient();

  useEffect(() => {
    loadRoles();
  }, [branchId]);

  const loadRoles = async () => {
    try {
      setLoading(true);
      const result = await apiClient.roles.getRoles({
        pageNumber: 1,
        pageSize: 100,
        branchId: branchId || undefined,
      });

      if (result.success && result.data) {
        setRoles(result.data.items);
      }
    } catch (error) {
      console.error('Failed to load roles:', error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Select value={value} onValueChange={onChange} disabled={loading}>
      <SelectTrigger className={className}>
        <SelectValue placeholder={loading ? 'Loading...' : placeholder} />
      </SelectTrigger>
      <SelectContent>
        <SelectItem value="__all__">All Roles</SelectItem>
        {roles.map((role) => (
          <SelectItem key={role.id} value={role.id}>
            {role.roleName}
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  );
}
