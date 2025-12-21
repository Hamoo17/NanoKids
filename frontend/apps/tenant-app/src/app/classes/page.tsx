'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useLocale, useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, School } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { useApiClient } from '@/lib/api-client';
import { useBranchContext } from '@/contexts/BranchContext';
import { BranchSelector } from '@/components/BranchSelector';
import type { ClassDto, CreateClassDto, UpdateClassDto, LevelDto, BranchDto } from '@nanokids/api-client';

const AGE_GROUPS = [
  { value: 'Infant', label: 'Infant (0-1 years)' },
  { value: 'Toddler', label: 'Toddler (1-2 years)' },
  { value: 'PreSchool', label: 'PreSchool (2-4 years)' },
  { value: 'Kindergarten', label: 'Kindergarten (4-6 years)' },
];

interface ClassFormData {
  name: string;
  description: string;
  capacity: number;
  ageGroup: 'Infant' | 'Toddler' | 'PreSchool' | 'Kindergarten';
  branchId: string;
  levelId: string;
  teacherId: string;
  isActive: boolean;
}

export default function ClassesPage() {
  const t = useTranslations('classes');
  const tCommon = useTranslations('common');
  const locale = useLocale();
  const router = useRouter();
  const apiClient = useApiClient();
  const { hasMultipleBranches, selectedBranches, isAllBranchesSelected } = useBranchContext();
  const [classes, setClasses] = useState<ClassDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [totalCount, setTotalCount] = useState(0);
  const [searchTerm, setSearchTerm] = useState('');
  const [filterActive, setFilterActive] = useState<boolean | ''>('');
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');
  const [levels, setLevels] = useState<LevelDto[]>([]);
  const [branches, setBranches] = useState<BranchDto[]>([]);
  
  // Helper function to add text alignment for Arabic
  const getTableHeadClass = (baseClass = '') => {
    const arabicClass = locale === 'ar' ? 'text-align-last-right' : '';
    return baseClass ? `${baseClass} ${arabicClass}` : arabicClass;
  };
  
  // Dialog state
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingClass, setEditingClass] = useState<ClassDto | null>(null);
  const [formData, setFormData] = useState<ClassFormData>({
    name: '',
    description: '',
    capacity: 20,
    ageGroup: 'PreSchool',
    branchId: '',
    levelId: '',
    teacherId: '',
    isActive: true,
  });
  const [formErrors, setFormErrors] = useState<Partial<Record<keyof ClassFormData, string>>>({});
  const [submitting, setSubmitting] = useState(false);
  
  // Delete dialog state
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [classToDelete, setClassToDelete] = useState<ClassDto | null>(null);

  const loadClasses = async () => {
    try {
      setLoading(true);
      const result = await apiClient.classes.getClasses({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        isActive: filterActive === '' ? undefined : filterActive,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
      });

      if (result.success && result.data) {
        setClasses(result.data.items);
        setTotalCount(result.data.totalCount);
      }
    } catch (error) {
      console.error('Failed to load classes:', error);
    } finally {
      setLoading(false);
    }
  };

  const loadLevels = async (branchId?: string) => {
    if (!branchId) {
      setLevels([]);
      return;
    }
    try {
      const result = await apiClient.levels.getLevels({
        branchId,
        pageSize: 100,
      });
      if (result.success && result.data) {
        setLevels(result.data.items);
      }
    } catch (error) {
      console.error('Failed to load levels:', error);
    }
  };

  const loadBranches = async () => {
    try {
      const result = await apiClient.branches.getBranches({
        pageSize: 100,
      });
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
    loadClasses();
  }, [page, rowsPerPage, searchTerm, filterActive, filterBranchId]);

  // Refresh data when branch selection changes
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadBranches();
      loadClasses();
    }, 2000);

    return () => clearTimeout(timer);
  }, [selectedBranches]);

  useEffect(() => {
    if (formData.branchId) {
      loadLevels(formData.branchId);
    }
  }, [formData.branchId]);

  const handleChangePage = (newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (newRowsPerPage: number) => {
    setRowsPerPage(newRowsPerPage);
    setPage(0);
  };

  const handleOpenDialog = (classItem?: ClassDto) => {
    if (classItem) {
      setEditingClass(classItem);
      setFormData({
        name: classItem.name,
        description: classItem.description || '',
        capacity: classItem.capacity,
        ageGroup: classItem.ageGroup as any,
        branchId: classItem.branchId,
        levelId: classItem.levelId || '',
        teacherId: classItem.teacherId || '',
        isActive: classItem.isActive,
      });
    } else {
      // Create mode - auto-select single branch if only one selected
      const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
      const autoSelectedBranch = !isAllBranchesSelected && actualSelectedBranches.length === 1 
        ? actualSelectedBranches[0] 
        : '';
      
      setEditingClass(null);
      setFormData({
        name: '',
        description: '',
        capacity: 20,
        ageGroup: 'PreSchool',
        branchId: autoSelectedBranch,
        levelId: '',
        teacherId: '',
        isActive: true,
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingClass(null);
    setFormErrors({});
  };

  const validateForm = (): boolean => {
    const errors: Partial<Record<keyof ClassFormData, string>> = {};

    if (!formData.name.trim()) {
      errors.name = t('nameRequired');
    } else if (formData.name.length > 128) {
      errors.name = t('nameMaxLength');
    }

    if (formData.description && formData.description.length > 512) {
      errors.description = t('descriptionMaxLength');
    }

    if (formData.capacity < 1) {
      errors.capacity = t('capacityMin');
    } else if (formData.capacity > 100) {
      errors.capacity = t('capacityMax');
    }

    if (!formData.branchId) {
      errors.branchId = t('branchRequired');
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    try {
      setSubmitting(true);

      if (editingClass) {
        const updateData: UpdateClassDto = {
          name: formData.name,
          description: formData.description || undefined,
          capacity: formData.capacity,
          ageGroup: formData.ageGroup,
          levelId: formData.levelId || undefined,
          teacherId: formData.teacherId || undefined,
          isActive: formData.isActive,
        };

        const result = await apiClient.classes.updateClass(editingClass.id, updateData);
        
        if (result.success) {
          await loadClasses();
          handleCloseDialog();
          toast.success(t('updateSuccess'));
        } else {
          toast.error(result.error || t('updateError'));
        }
      } else {
        const createData: CreateClassDto = {
          name: formData.name,
          description: formData.description || undefined,
          capacity: formData.capacity,
          ageGroup: formData.ageGroup,
          branchId: formData.branchId,
          levelId: formData.levelId || undefined,
          teacherId: formData.teacherId || undefined,
          isActive: formData.isActive,
        };

        const result = await apiClient.classes.createClass(createData);
        
        if (result.success) {
          await loadClasses();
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
      console.error('Failed to save class:', error);
      toast.error(error?.error || t(editingClass ? 'updateError' : 'createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (classItem: ClassDto) => {
    if (classItem.studentCount > 0) {
      toast.error(t('deleteErrorStudents'));
      return;
    }
    
    setClassToDelete(classItem);
    setDeleteDialogOpen(true);
  };

  const confirmDelete = async () => {
    if (!classToDelete) return;

    try {
      const result = await apiClient.classes.deleteClass(classToDelete.id);
      
      if (result.success) {
        await loadClasses();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete class:', error);
      toast.error(error?.error || t('deleteError'));
    } finally {
      setDeleteDialogOpen(false);
      setClassToDelete(null);
    }
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <School className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addClass')}
        </Button>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="pt-6">
          <div className={`grid grid-cols-1 gap-4 ${hasMultipleBranches ? 'md:grid-cols-5' : 'md:grid-cols-4'}`}>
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
                  allowAll={true}
                  placeholder={t('allBranches')}
                  filterBySelected={true}
                />
              </div>
            )}
            <div>
              <Select value={filterActive === '' ? 'all' : String(filterActive)} onValueChange={(value) => setFilterActive(value === 'all' ? '' : value === 'true')}>
                <SelectTrigger>
                  <SelectValue placeholder={t('status')} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">{t('allStatuses')}</SelectItem>
                  <SelectItem value="true">{tCommon('active')}</SelectItem>
                  <SelectItem value="false">{tCommon('inactive')}</SelectItem>
                </SelectContent>
              </Select>
            </div>
            <div className="flex justify-end">
              <Button variant="outline" size="icon" onClick={loadClasses} disabled={loading}>
                <RefreshCw className="h-4 w-4" />
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Table */}
      <Card>
        <CardContent className="p-0">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead className={getTableHeadClass()}>{t('name')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('ageGroup')}</TableHead>
                <TableHead className={getTableHeadClass('text-center')}>{t('capacity')}</TableHead>
                <TableHead className={getTableHeadClass('text-center')}>{t('students')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('teacher')}</TableHead>
                {hasMultipleBranches && <TableHead className={getTableHeadClass()}>{t('branch')}</TableHead>}
                <TableHead className={getTableHeadClass('text-center')}>{t('status')}</TableHead>
                <TableHead className={getTableHeadClass('text-right')}>{tCommon('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 8 : 7} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : classes.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 8 : 7} className="text-center py-8 text-gray-500">
                    {t('noClasses')}
                  </TableCell>
                </TableRow>
              ) : (
                classes.map((classItem) => (
                  <TableRow key={classItem.id}>
                    <TableCell>
                      <div>
                        <p className="font-medium">{classItem.name}</p>
                        {classItem.description && (
                          <p className="text-sm text-gray-500">{classItem.description}</p>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>{classItem.ageGroup}</TableCell>
                    <TableCell className="text-center">{classItem.capacity}</TableCell>
                    <TableCell className="text-center">
                      <Badge variant={classItem.studentCount >= classItem.capacity ? 'destructive' : 'secondary'}>
                        {classItem.studentCount}
                      </Badge>
                    </TableCell>
                    <TableCell>
                      {classItem.teacherName || <span className="text-gray-500">No teacher</span>}
                    </TableCell>
                    {hasMultipleBranches && <TableCell>{classItem.branchName}</TableCell>}
                    <TableCell className="text-center">
                      <Badge variant={classItem.isActive ? 'default' : 'secondary'}>
                        {classItem.isActive ? tCommon('active') : tCommon('inactive')}
                      </Badge>
                    </TableCell>
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button variant="ghost" size="sm" onClick={() => handleOpenDialog(classItem)}>
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button variant="ghost" size="sm" onClick={() => handleDeleteClick(classItem)}>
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
                <Button variant="outline" size="sm" onClick={() => setPage(0)} disabled={page === 0}>
                  {t('first')}
                </Button>
                <Button variant="outline" size="sm" onClick={() => setPage(page - 1)} disabled={page === 0}>
                  {t('previous')}
                </Button>
                <Button variant="outline" size="sm" onClick={() => setPage(page + 1)} disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>
                  {t('next')}
                </Button>
                <Button variant="outline" size="sm" onClick={() => setPage(Math.ceil(totalCount / rowsPerPage) - 1)} disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>
                  {t('last')}
                </Button>
              </div>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Create/Edit Dialog */}
      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent className="sm:max-w-[600px]">
          <DialogHeader>
            <DialogTitle>{editingClass ? t('editClass') : t('createNewClass')}</DialogTitle>
          </DialogHeader>
          
          <div className="grid gap-4 py-4">
            <div className="grid gap-2">
              <Label htmlFor="name">{t('className')} *</Label>
              <Input
                id="name"
                value={formData.name}
                onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                className={formErrors.name ? 'border-red-500' : ''}
              />
              {formErrors.name && <p className="text-sm text-red-500">{formErrors.name}</p>}
            </div>

            <div className="grid gap-2">
              <Label htmlFor="description">{t('description')}</Label>
              <Input
                id="description"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                className={formErrors.description ? 'border-red-500' : ''}
              />
              {formErrors.description && <p className="text-sm text-red-500">{formErrors.description}</p>}
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="ageGroup">{t('ageGroup')} *</Label>
                <Select value={formData.ageGroup} onValueChange={(value) => setFormData({ ...formData, ageGroup: value as any })}>
                  <SelectTrigger className={formErrors.ageGroup ? 'border-red-500' : ''}>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    {AGE_GROUPS.map((group) => (
                      <SelectItem key={group.value} value={group.value}>
                        {group.label}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
                {formErrors.ageGroup && <p className="text-sm text-red-500">{formErrors.ageGroup}</p>}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="capacity">{t('capacity')} *</Label>
                <Input
                  id="capacity"
                  type="number"
                  min={1}
                  max={100}
                  value={formData.capacity}
                  onChange={(e) => setFormData({ ...formData, capacity: parseInt(e.target.value) || 0 })}
                  className={formErrors.capacity ? 'border-red-500' : ''}
                />
                {formErrors.capacity && <p className="text-sm text-red-500">{formErrors.capacity}</p>}
              </div>
            </div>

            {!editingClass && (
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

            <div className="grid gap-2">
              <Label htmlFor="levelId">Level</Label>
              <Select 
                value={formData.levelId || 'none'} 
                onValueChange={(value) => setFormData({ ...formData, levelId: value === 'none' ? '' : value })}
                disabled={!formData.branchId || levels.length === 0}
              >
                <SelectTrigger>
                  <SelectValue placeholder="Select a level (optional)" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="none">No Level</SelectItem>
                  {levels.map((level) => (
                    <SelectItem key={level.id} value={level.id}>
                      {level.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
              <p className="text-sm text-gray-500">Optional - Assign a level to this class</p>
            </div>

            <div className="grid gap-2">
              <Label htmlFor="teacherId">{t('teacher')} ({t('optional')})</Label>
              <Input
                id="teacherId"
                value={formData.teacherId}
                onChange={(e) => setFormData({ ...formData, teacherId: e.target.value })}
              />
              <p className="text-sm text-gray-500">{t('assignTeacher')}</p>
            </div>

            <div className="grid gap-2">
              <Label htmlFor="isActive">{t('status')}</Label>
              <Select value={String(formData.isActive)} onValueChange={(value) => setFormData({ ...formData, isActive: value === 'true' })}>
                <SelectTrigger>
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="true">{tCommon('active')}</SelectItem>
                  <SelectItem value="false">{tCommon('inactive')}</SelectItem>
                </SelectContent>
              </Select>
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={handleCloseDialog} disabled={submitting}>
              {tCommon('cancel')}
            </Button>
            <Button onClick={handleSubmit} disabled={submitting}>
              {submitting ? t('saving') : editingClass ? tCommon('save') : tCommon('create')}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteClass')}</AlertDialogTitle>
            <AlertDialogDescription>
              {classToDelete && t('deleteConfirm', { name: classToDelete.name })}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>{tCommon('cancel')}</AlertDialogCancel>
            <AlertDialogAction 
              onClick={confirmDelete} 
              className="bg-red-600 hover:bg-red-700"
            >
              {t('delete')}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
