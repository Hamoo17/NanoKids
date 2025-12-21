'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useLocale, useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, Layers } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { useApiClient } from '@/lib/api-client';
import { useBranchContext } from '@/contexts/BranchContext';
import { BranchSelector } from '@/components/BranchSelector';
import type { LevelDto, CreateLevelDto, UpdateLevelDto, BranchDto } from '@nanokids/api-client';

interface LevelFormData {
  name: string;
  branchId: string;
}

export default function LevelsPage() {
  const t = useTranslations('levels');
  const tCommon = useTranslations('common');
  const locale = useLocale();
  
  // Helper function to add text alignment for Arabic
  const getTableHeadClass = (baseClass = '') => {
    const arabicClass = locale === 'ar' ? 'text-align-last-right' : '';
    return baseClass ? `${baseClass} ${arabicClass}` : arabicClass;
  };
  
  const apiClient = useApiClient();
  const { hasMultipleBranches, selectedBranches, isAllBranchesSelected } = useBranchContext();
  const router = useRouter();
  
  // Data state
  const [levels, setLevels] = useState<LevelDto[]>([]);
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  
  // Pagination state
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  
  // Filter state
  const [searchTerm, setSearchTerm] = useState('');
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');
  
  // Dialog state
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingLevel, setEditingLevel] = useState<LevelDto | null>(null);
  const [formData, setFormData] = useState<LevelFormData>({
    name: '',
    branchId: '',
  });
  const [formErrors, setFormErrors] = useState<Partial<Record<keyof LevelFormData, string>>>({});
  const [submitting, setSubmitting] = useState(false);
  
  // Delete dialog state
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [levelToDelete, setLevelToDelete] = useState<LevelDto | null>(null);

  const loadLevels = async () => {
    try {
      setLoading(true);
      const result = await apiClient.levels.getLevels({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
      });

      if (result.success && result.data) {
        setLevels(result.data.items);
        setTotalCount(result.data.totalCount);
      }
    } catch (error) {
      console.error('Failed to load levels:', error);
    } finally {
      setLoading(false);
    }
  };

  const loadBranches = async () => {
    try {
      const result = await apiClient.branches.getBranches({ pageSize: 100 });
      if (result.success && result.data) {
        setBranches(result.data.items);
      }
    } catch (error) {
      console.error('Failed to load branches:', error);
    }
  };

  useEffect(() => {
    loadBranches();
    // Sync filter with context on mount
    if (isAllBranchesSelected || selectedBranches.length > 1) {
      setFilterBranchId('__all__');
    } else if (selectedBranches.length === 1) {
      setFilterBranchId(selectedBranches[0]);
    }
  }, []);

  useEffect(() => {
    loadLevels();
  }, [page, rowsPerPage, searchTerm, filterBranchId]);

  // Refresh data when branch selection changes
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadBranches();
      loadLevels();
    }, 2000);

    return () => clearTimeout(timer);
  }, [selectedBranches]);

  const handleOpenDialog = (level?: LevelDto) => {
    if (level) {
      setEditingLevel(level);
      setFormData({
        name: level.name,
        branchId: level.branchId,
      });
    } else {
      // Create mode - auto-select single branch if only one selected
      const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
      const autoSelectedBranch = !isAllBranchesSelected && actualSelectedBranches.length === 1 
        ? actualSelectedBranches[0] 
        : '';
      
      setEditingLevel(null);
      setFormData({
        name: '',
        branchId: autoSelectedBranch,
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingLevel(null);
    setFormData({
      name: '',
      branchId: '',
    });
    setFormErrors({});
  };

  const validateForm = (): boolean => {
    const errors: Partial<Record<keyof LevelFormData, string>> = {};

    if (!formData.name.trim()) {
      errors.name = t('nameRequired');
    } else if (formData.name.length > 128) {
      errors.name = t('nameMaxLength');
    }

    if (!editingLevel && !formData.branchId) {
      errors.branchId = t('branchRequired');
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    setSubmitting(true);
    try {
      if (editingLevel) {
        const updateData: UpdateLevelDto = {
          name: formData.name,
        };
        
        const result = await apiClient.levels.updateLevel(editingLevel.id, updateData);
        
        if (result.success) {
          await loadLevels();
          handleCloseDialog();
          toast.success(t('updateSuccess'));
        } else {
          if (result.validationErrors) {
            toast.error(result.validationErrors.join('\n'));
          } else {
            toast.error(result.error || t('updateError'));
          }
        }
      } else {
        const createData: CreateLevelDto = {
          name: formData.name,
          branchId: formData.branchId,
        };
        
        const result = await apiClient.levels.createLevel(createData);
        
        if (result.success) {
          await loadLevels();
          handleCloseDialog();
          toast.success(t('createSuccess'));
        } else {
          if (result.validationErrors) {
            toast.error(result.validationErrors.join('\n'));
          } else {
            toast.error(result.error || t('createError'));
          }
        }
      }
    } catch (error: any) {
      console.error('Failed to save level:', error);
      toast.error(error?.error || t(editingLevel ? 'updateError' : 'createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (level: LevelDto) => {
    setLevelToDelete(level);
    setDeleteDialogOpen(true);
  };

  const confirmDelete = async () => {
    if (!levelToDelete) return;

    try {
      const result = await apiClient.levels.deleteLevel(levelToDelete.id);
      
      if (result.success) {
        await loadLevels();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete level:', error);
      toast.error(error?.error || t('deleteError'));
    } finally {
      setDeleteDialogOpen(false);
      setLevelToDelete(null);
    }
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Layers className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addLevel')}
        </Button>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="pt-6">
          <div className={`grid grid-cols-1 gap-4 ${hasMultipleBranches ? 'md:grid-cols-4' : 'md:grid-cols-3'}`}>
            {/* Search */}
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

            {/* Branch Filter */}
            {hasMultipleBranches && (
              <div>
                <BranchSelector
                  value={filterBranchId}
                  onChange={setFilterBranchId}
                  placeholder={t('allBranches')}
                  allowAll
                  filterBySelected={true}
                />
              </div>
            )}

            {/* Refresh Button */}
            <div className="flex justify-end">
              <Button variant="outline" onClick={loadLevels}>
                <RefreshCw className="mr-2 h-4 w-4" />
                {t('refresh')}
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Table */}
      <Card>
        <CardHeader>
          <CardTitle>{t('title')}</CardTitle>
        </CardHeader>
        <CardContent>
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead className={getTableHeadClass()}>{t('name')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('classes')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('students')}</TableHead>
                {hasMultipleBranches && <TableHead className={getTableHeadClass()}>{t('branch')}</TableHead>}
                <TableHead className={getTableHeadClass('text-right')}>{tCommon('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 5 : 4} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : levels.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 5 : 4} className="text-center py-8 text-gray-500">
                    {t('noLevels')}
                  </TableCell>
                </TableRow>
              ) : (
                levels.map((level) => (
                  <TableRow key={level.id}>
                    <TableCell>
                      <p className="font-medium">{level.name}</p>
                    </TableCell>
                    <TableCell>
                      <Badge variant="secondary">
                        {t('classCount', { count: level.classCount })}
                      </Badge>
                    </TableCell>
                    <TableCell>
                      <Badge variant="secondary">
                        {t('studentCount', { count: level.studentCount })}
                      </Badge>
                    </TableCell>
                    {hasMultipleBranches && <TableCell>{level.branchName}</TableCell>}
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleOpenDialog(level)}
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleDeleteClick(level)}
                        >
                          <Trash2 className="h-4 w-4 text-red-600" />
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                ))
              )}
            </TableBody>
          </Table>
          
          {/* Pagination */}
          {!loading && levels.length > 0 && (
            <div className="flex items-center justify-between px-6 py-4 border-t">
              <div className="text-sm text-gray-500">
                {t('showingResults', {
                  from: page * rowsPerPage + 1,
                  to: Math.min((page + 1) * rowsPerPage, totalCount),
                  total: totalCount
                })}
              </div>
              <div className="flex items-center gap-2">
                <Select 
                  value={rowsPerPage.toString()} 
                  onValueChange={(value) => {
                    setRowsPerPage(parseInt(value));
                    setPage(0);
                  }}
                >
                  <SelectTrigger className="w-[100px]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="5">5</SelectItem>
                    <SelectItem value="10">10</SelectItem>
                    <SelectItem value="25">25</SelectItem>
                    <SelectItem value="50">50</SelectItem>
                  </SelectContent>
                </Select>
                <span className="text-sm text-gray-500">{t('perPage')}</span>
                
                <div className="flex gap-1 ml-4">
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setPage(0)}
                    disabled={page === 0}
                  >
                    {t('first')}
                  </Button>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setPage(page - 1)}
                    disabled={page === 0}
                  >
                    {t('previous')}
                  </Button>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setPage(page + 1)}
                    disabled={(page + 1) * rowsPerPage >= totalCount}
                  >
                    {t('next')}
                  </Button>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setPage(Math.floor(totalCount / rowsPerPage))}
                    disabled={(page + 1) * rowsPerPage >= totalCount}
                  >
                    {t('last')}
                  </Button>
                </div>
              </div>
            </div>
          )}
        </CardContent>
      </Card>

      {/* Create/Edit Dialog */}
      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent className="sm:max-w-[500px]">
          <DialogHeader>
            <DialogTitle>
              {editingLevel ? t('editLevel') : t('createNewLevel')}
            </DialogTitle>
          </DialogHeader>

          <div className="grid gap-4 py-4">
            {/* Name Field */}
            <div className="grid gap-2">
              <Label htmlFor="name">{t('name')} *</Label>
              <Input
                id="name"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                className={formErrors.name ? 'border-red-500' : ''}
              />
              {formErrors.name && (
                <p className="text-sm text-red-500">{formErrors.name}</p>
              )}
            </div>

            {/* Branch Field (only for create) */}
            {!editingLevel && (
              <div className="grid gap-2">
                <Label htmlFor="branchId">{t('branch')} *</Label>
                {!hasMultipleBranches ? (
                  <Input
                    id="branchId"
                    value={branches.find(b => b.id === formData.branchId)?.name || 'Loading...'}
                    disabled
                    className="bg-gray-50"
                  />
                ) : (
                  <BranchSelector
                    value={formData.branchId}
                    onChange={(value) => setFormData({ ...formData, branchId: value })}
                    className={formErrors.branchId ? 'border-red-500' : ''}
                    filterBySelected={true}
                  />
                )}
                {formErrors.branchId && (
                  <p className="text-sm text-red-500">{formErrors.branchId}</p>
                )}
              </div>
            )}
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={handleCloseDialog} disabled={submitting}>
              {tCommon('cancel')}
            </Button>
            <Button onClick={handleSubmit} disabled={submitting}>
              {submitting ? t('saving') : (editingLevel ? tCommon('save') : tCommon('create'))}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteLevel')}</AlertDialogTitle>
            <AlertDialogDescription>
              {levelToDelete && t('deleteConfirm', { name: levelToDelete.name })}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>{tCommon('cancel')}</AlertDialogCancel>
            <AlertDialogAction onClick={confirmDelete} className="bg-red-600 hover:bg-red-700">
              {tCommon('delete')}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
