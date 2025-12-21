'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useTranslations, useLocale } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, Briefcase } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { useApiClient } from '@/lib/api-client';
import { BranchSelector } from '@/components/BranchSelector';
import { useBranchContext } from '@/contexts/BranchContext';
import type { RoleDto, CreateRoleDto, UpdateRoleDto } from '@nanokids/api-client';

interface FormData {
  roleName: string;
  branchId: string;
}

interface FormErrors {
  [key: string]: string;
}

export default function RolesPage() {
  // Translations
  const t = useTranslations('roles');
  const tCommon = useTranslations('common');
  const locale = useLocale();
  
  // RTL Support Helper
  const getTableHeadClass = (baseClass = '') => {
    const arabicClass = locale === 'ar' ? 'text-align-last-right' : '';
    return baseClass ? `${baseClass} ${arabicClass}` : arabicClass;
  };
  
  const router = useRouter();
  const { isAllBranchesSelected, selectedBranches, hasMultipleBranches } = useBranchContext();
  const apiClient = useApiClient();

  const [roles, setRoles] = useState<RoleDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [searchTerm, setSearchTerm] = useState('');
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');

  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingRole, setEditingRole] = useState<RoleDto | null>(null);
  const [formData, setFormData] = useState<FormData>({
    roleName: '',
    branchId: '',
  });
  const [formErrors, setFormErrors] = useState<FormErrors>({});
  const [submitting, setSubmitting] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [roleToDelete, setRoleToDelete] = useState<RoleDto | null>(null);

  useEffect(() => {
    if (isAllBranchesSelected || selectedBranches.length > 1) {
      setFilterBranchId('__all__');
    } else if (selectedBranches.length === 1) {
      setFilterBranchId(selectedBranches[0]);
    }
  }, [isAllBranchesSelected, selectedBranches]);

  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadRoles();
    }, 2000);
    return () => clearTimeout(timer);
  }, [selectedBranches]);

  const loadRoles = async () => {
    try {
      setLoading(true);
      const result = await apiClient.roles.getRoles({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
      });

      if (result.success && result.data) {
        setRoles(result.data.items);
        setTotalCount(result.data.totalCount);
      }
    } catch (error) {
      console.error('Failed to load roles:', error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadRoles();
  }, [page, rowsPerPage, searchTerm, filterBranchId]);

  const handleOpenDialog = (role?: RoleDto) => {
    if (role) {
      setEditingRole(role);
      setFormData({
        roleName: role.roleName,
        branchId: role.branchId,
      });
    } else {
      setEditingRole(null);
      setFormData({
        roleName: '',
        branchId: '',
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingRole(null);
    setFormErrors({});
  };

  const validateForm = (): boolean => {
    const errors: FormErrors = {};

    if (!formData.roleName.trim()) {
      errors.roleName = t('roleNameRequired');
    } else if (formData.roleName.length > 128) {
      errors.roleName = t('roleNameMaxLength');
    }

    if (!editingRole && !formData.branchId) {
      errors.branchId = t('branchRequired');
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    try {
      setSubmitting(true);

      if (editingRole) {
        const updateData: UpdateRoleDto = {
          roleName: formData.roleName,
        };

        const result = await apiClient.roles.updateRole(editingRole.id, updateData);

        if (result.success) {
          await loadRoles();
          handleCloseDialog();
          toast.success(t('updateSuccess'));
        } else {
          toast.error(result.error || t('updateError'));
        }
      } else {
        const createData: CreateRoleDto = {
          roleName: formData.roleName,
          branchId: formData.branchId,
        };

        const result = await apiClient.roles.createRole(createData);

        if (result.success) {
          await loadRoles();
          handleCloseDialog();
          toast.success(t('createSuccess'));
        } else {
          toast.error(result.error || t('createError'));
        }
      }
    } catch (error: any) {
      console.error('Failed to save role:', error);
      toast.error(error?.error || t('createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (role: RoleDto) => {
    setRoleToDelete(role);
    setDeleteDialogOpen(true);
  };

  const confirmDelete = async () => {
    if (!roleToDelete) return;

    try {
      const result = await apiClient.roles.deleteRole(roleToDelete.id);

      if (result.success) {
        await loadRoles();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete role:', error);
      toast.error(error?.error || t('deleteError'));
    } finally {
      setDeleteDialogOpen(false);
      setRoleToDelete(null);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Briefcase className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addRole')}
        </Button>
      </div>

      <Card>
        <CardContent className="pt-6">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
            <div className="md:col-span-2">
              <div className="relative">
                <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-gray-400" />
                <Input
                  placeholder={t('searchPlaceholder')}
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="pl-10"
                />
              </div>
            </div>

            {hasMultipleBranches && (
              <div>
                <BranchSelector
                  value={filterBranchId}
                  onChange={(value) => setFilterBranchId(value)}
                  filterBySelected={true}
                  placeholder={t('allBranches')}
                />
              </div>
            )}

            <div className="flex justify-end">
              <Button variant="outline" size="icon" onClick={loadRoles} disabled={loading}>
                <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardContent className="p-0">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead className={getTableHeadClass()}>{t('roleName')}</TableHead>
                {hasMultipleBranches && <TableHead className={getTableHeadClass()}>{t('branch')}</TableHead>}
                <TableHead className={getTableHeadClass()}>{t('staffCount')}</TableHead>
                <TableHead className={getTableHeadClass('text-right')}>{tCommon('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 4 : 3} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : roles.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 4 : 3} className="text-center py-8 text-gray-500">
                    {t('noRoles')}
                  </TableCell>
                </TableRow>
              ) : (
                roles.map((role) => (
                  <TableRow key={role.id}>
                    <TableCell className="font-medium">{role.roleName}</TableCell>
                    {hasMultipleBranches && <TableCell>{role.branchName}</TableCell>}
                    <TableCell>{role.staffCount}</TableCell>
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button variant="ghost" size="sm" onClick={() => handleOpenDialog(role)}>
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button variant="ghost" size="sm" onClick={() => handleDeleteClick(role)}>
                          <Trash2 className="h-4 w-4 text-red-600" />
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                ))
              )}
            </TableBody>
          </Table>

          {!loading && roles.length > 0 && (
            <div className="flex items-center justify-between px-6 py-4 border-t">
              <div className="text-sm text-gray-500">
                {t('showingResults', {
                  from: page * rowsPerPage + 1,
                  to: Math.min((page + 1) * rowsPerPage, totalCount),
                  total: totalCount
                })}
              </div>
              <div className="flex items-center gap-2">
                <Select value={String(rowsPerPage)} onValueChange={(value) => { setRowsPerPage(parseInt(value)); setPage(0); }}>
                  <SelectTrigger className="w-[120px]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="5">5 {t('perPage')}</SelectItem>
                    <SelectItem value="10">10 {t('perPage')}</SelectItem>
                    <SelectItem value="25">25 {t('perPage')}</SelectItem>
                    <SelectItem value="50">50 {t('perPage')}</SelectItem>
                  </SelectContent>
                </Select>
                <div className="flex gap-1">
                  <Button variant="outline" size="sm" onClick={() => setPage(0)} disabled={page === 0}>{t('first')}</Button>
                  <Button variant="outline" size="sm" onClick={() => setPage(page - 1)} disabled={page === 0}>{t('previous')}</Button>
                  <Button variant="outline" size="sm" onClick={() => setPage(page + 1)} disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>{t('next')}</Button>
                  <Button variant="outline" size="sm" onClick={() => setPage(Math.ceil(totalCount / rowsPerPage) - 1)} disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>{t('last')}</Button>
                </div>
              </div>
            </div>
          )}
        </CardContent>
      </Card>

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>{editingRole ? t('editRole') : t('createNewRole')}</DialogTitle>
          </DialogHeader>

          <div className="grid gap-4 py-4">
            <div className="grid gap-2">
              <Label htmlFor="roleName">{t('roleName')} *</Label>
              <Input
                id="roleName"
                value={formData.roleName}
                onChange={(e) => setFormData({ ...formData, roleName: e.target.value })}
                className={formErrors.roleName ? 'border-red-500' : ''}
              />
              {formErrors.roleName && <p className="text-sm text-red-500">{formErrors.roleName}</p>}
            </div>

            {!editingRole && (
              <div className="grid gap-2">
                <Label htmlFor="branchId">{t('branch')} *</Label>
                <BranchSelector
                  value={formData.branchId}
                  onChange={(value) => setFormData({ ...formData, branchId: value })}
                  className={formErrors.branchId ? 'border-red-500' : ''}
                  filterBySelected={true}
                />
                {formErrors.branchId && <p className="text-sm text-red-500">{formErrors.branchId}</p>}
              </div>
            )}
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={handleCloseDialog} disabled={submitting}>{tCommon('cancel')}</Button>
            <Button onClick={handleSubmit} disabled={submitting}>
              {submitting ? t('saving') : (editingRole ? tCommon('save') : tCommon('create'))}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteRole')}</AlertDialogTitle>
            <AlertDialogDescription>
              {roleToDelete && (
                <>
                  {t('deleteConfirm', { name: roleToDelete.roleName })}
                  <br />
                  {t('deleteWarning', { count: roleToDelete.staffCount })}
                </>
              )}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>{tCommon('cancel')}</AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmDelete}
              className="bg-red-600 hover:bg-red-700"
            >
              {tCommon('delete')}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
