'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useLocale, useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, Users, UserPlus } from 'lucide-react';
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
import type { ParentDto, CreateParentDto, UpdateParentDto, StudentDto, CreateStudentDto, BranchDto } from '@nanokids/api-client';

// ========================================
// Type Definitions
// ========================================

interface FormData {
  fatherName: string;
  fatherPhone: string;
  fatherEmail: string;
  motherName: string;
  motherPhone: string;
  address: string;
  parentStatus: 'Active' | 'Inactive' | 'Blocked';
  branchId: string;
}

interface FormErrors {
  [key: string]: string;
}

// ========================================
// Main Component
// ========================================

export default function ParentsPage() {
  // Translations
  const t = useTranslations('parents');
  const tCommon = useTranslations('common');
  const locale = useLocale();
  
  // Helper function to add text alignment for Arabic
  const getTableHeadClass = (baseClass = '') => {
    const arabicClass = locale === 'ar' ? 'text-align-last-right' : '';
    return baseClass ? `${baseClass} ${arabicClass}` : arabicClass;
  };
  
  // API Client
  const apiClient = useApiClient();
  const { hasMultipleBranches, selectedBranches, isAllBranchesSelected } = useBranchContext();
  const router = useRouter();
  
  // ========================================
  // State Management
  // ========================================
  
  // Data state
  const [parents, setParents] = useState<ParentDto[]>([]);
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  
  // Pagination state
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  
  // Filter state
  const [searchTerm, setSearchTerm] = useState('');
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');
  const [filterStatus, setFilterStatus] = useState<string>('');
  
  // Dialog state
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingParent, setEditingParent] = useState<ParentDto | null>(null);
  const [formData, setFormData] = useState<FormData>({
    fatherName: '',
    fatherPhone: '',
    fatherEmail: '',
    motherName: '',
    motherPhone: '',
    address: '',
    parentStatus: 'Active',
    branchId: '',
  });
  const [formErrors, setFormErrors] = useState<FormErrors>({});
  const [submitting, setSubmitting] = useState(false);

  // Delete confirmation state
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [parentToDelete, setParentToDelete] = useState<ParentDto | null>(null);

  // Parent selection for new student (when clicking UserPlus in actions)
  const [selectedParentForStudent, setSelectedParentForStudent] = useState<ParentDto | null>(null);

  // Create new student dialog state
  const [createStudentDialogOpen, setCreateStudentDialogOpen] = useState(false);
  const [studentFormData, setStudentFormData] = useState({
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    gender: 'Male' as 'Male' | 'Female',
    enrollmentDate: new Date().toISOString().split('T')[0],
    branchId: '',
  });
  const [studentFormErrors, setStudentFormErrors] = useState<{[key: string]: string}>({});
  const [creatingStudent, setCreatingStudent] = useState(false);

  // ========================================
  // Data Loading
  // ========================================

  const loadParents = async () => {
    try {
      setLoading(true);
      const result = await apiClient.parents.getParents({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
        parentStatus: filterStatus || undefined,
      });

      if (result.success && result.data) {
        setParents(result.data.items);
        setTotalCount(result.data.totalCount);
      } else {
        console.error('Failed to load parents:', result.error);
      }
    } catch (error) {
      console.error('Failed to load parents:', error);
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
    loadParents();
  }, [page, rowsPerPage, searchTerm, filterBranchId, filterStatus]);

  // Refresh data when branch selection changes
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadBranches();
      loadParents();
    }, 2000);

    return () => clearTimeout(timer);
  }, [selectedBranches]);

  // ========================================
  // Pagination Handlers
  // ========================================

  const handleChangePage = (newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (newRowsPerPage: number) => {
    setRowsPerPage(newRowsPerPage);
    setPage(0);
  };

  // ========================================
  // Dialog Handlers
  // ========================================

  const handleOpenDialog = (parent?: ParentDto) => {
    if (parent) {
      // Edit mode
      setEditingParent(parent);
      setFormData({
        fatherName: parent.fatherName,
        fatherPhone: parent.fatherPhone || '',
        fatherEmail: parent.fatherEmail || '',
        motherName: parent.motherName || '',
        motherPhone: parent.motherPhone || '',
        address: parent.address || '',
        parentStatus: parent.parentStatus as 'Active' | 'Inactive' | 'Blocked',
        branchId: parent.branchId,
      });
    } else {
      // Create mode - auto-select single branch if only one selected
      const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
      const autoSelectedBranch = !isAllBranchesSelected && actualSelectedBranches.length === 1 
        ? actualSelectedBranches[0] 
        : '';
      
      setEditingParent(null);
      setFormData({
        fatherName: '',
        fatherPhone: '',
        fatherEmail: '',
        motherName: '',
        motherPhone: '',
        address: '',
        parentStatus: 'Active',
        branchId: autoSelectedBranch,
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingParent(null);
    setFormErrors({});
  };

  // ========================================
  // Form Validation
  // ========================================

  const validateForm = (): boolean => {
    const errors: FormErrors = {};

    // Father name validation
    if (!formData.fatherName.trim()) {
      errors.fatherName = t('fatherNameRequired');
    } else if (formData.fatherName.length > 128) {
      errors.fatherName = t('fatherNameMaxLength');
    }

    // Father phone validation
    if (!formData.fatherPhone.trim()) {
      errors.fatherPhone = t('fatherPhoneRequired');
    } else if (!/^\+?[\d\s-()]{10,20}$/.test(formData.fatherPhone)) {
      errors.fatherPhone = t('fatherPhoneInvalid');
    }

    // Father email validation (optional but must be valid if provided)
    if (formData.fatherEmail && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.fatherEmail)) {
      errors.fatherEmail = t('fatherEmailInvalid');
    }

    // Mother name validation
    if (formData.motherName && formData.motherName.length > 128) {
      errors.motherName = t('motherNameMaxLength');
    }

    // Mother phone validation
    if (formData.motherPhone && !/^\+?[\d\s-()]{10,20}$/.test(formData.motherPhone)) {
      errors.motherPhone = t('motherPhoneInvalid');
    }

    // Address validation
    if (formData.address && formData.address.length > 512) {
      errors.address = t('addressMaxLength');
    }

    // Branch validation (only for create)
    if (!editingParent && !formData.branchId) {
      errors.branchId = t('branchRequired');
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  // ========================================
  // CRUD Operations
  // ========================================

  const handleSubmit = async () => {
    if (!validateForm()) return;

    try {
      setSubmitting(true);

      if (editingParent) {
        // UPDATE
        const updateData: UpdateParentDto = {
          fatherName: formData.fatherName,
          fatherPhone: formData.fatherPhone,
          fatherEmail: formData.fatherEmail || undefined,
          motherName: formData.motherName || undefined,
          motherPhone: formData.motherPhone || undefined,
          address: formData.address || undefined,
          parentStatus: formData.parentStatus,
        };

        const result = await apiClient.parents.updateParent(editingParent.id, updateData);
        
        if (result.success) {
          await loadParents();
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
        // CREATE
        const createData: CreateParentDto = {
          fatherName: formData.fatherName,
          fatherPhone: formData.fatherPhone || undefined,
          fatherEmail: formData.fatherEmail || undefined,
          motherName: formData.motherName || undefined,
          motherPhone: formData.motherPhone || undefined,
          address: formData.address || undefined,
          branchId: formData.branchId,
        };

        const result = await apiClient.parents.createParent(createData);
        
        if (result.success) {
          await loadParents();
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
      console.error('Failed to save parent:', error);
      toast.error(error?.error || t(editingParent ? 'updateError' : 'createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (parent: ParentDto) => {
    setParentToDelete(parent);
    setDeleteDialogOpen(true);
  };

  // ========================================
  // Create Student Dialog Handlers
  // ========================================

  const handleOpenCreateStudentDialog = () => {
    setStudentFormData({
      firstName: '',
      lastName: '',
      dateOfBirth: '',
      gender: 'Male',
      enrollmentDate: new Date().toISOString().split('T')[0],
      branchId: '',
    });
    setStudentFormErrors({});
    setCreateStudentDialogOpen(true);
  };

  const validateStudentForm = (): boolean => {
    const errors: {[key: string]: string} = {};

    if (!studentFormData.firstName.trim()) {
      errors.firstName = 'First name is required';
    }

    if (!studentFormData.lastName.trim()) {
      errors.lastName = 'Last name is required';
    }

    if (!studentFormData.dateOfBirth) {
      errors.dateOfBirth = 'Date of birth is required';
    }

    if (!studentFormData.branchId) {
      errors.branchId = 'Branch is required';
    }

    setStudentFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleCreateStudent = async () => {
    if (!validateStudentForm()) return;

    try {
      setCreatingStudent(true);

      const createData: CreateStudentDto = {
        firstName: studentFormData.firstName,
        lastName: studentFormData.lastName,
        dateOfBirth: studentFormData.dateOfBirth, // Keep as YYYY-MM-DD for DateOnly
        gender: studentFormData.gender,
        branchId: studentFormData.branchId,
      };

      // Only add enrollmentDate if it's set and valid
      if (studentFormData.enrollmentDate) {
        createData.enrollmentDate = new Date(studentFormData.enrollmentDate + 'T00:00:00Z').toISOString();
      }

      // Only add parentId if it's set
      if (selectedParentForStudent?.id) {
        createData.parentId = selectedParentForStudent.id;
      }

      const result = await apiClient.students.createStudent(createData);

      if (result.success) {
        if (selectedParentForStudent) {
          toast.success(`Student created and assigned to ${selectedParentForStudent.fatherName}`);
        } else {
          toast.success('Student created successfully');
        }
        setCreateStudentDialogOpen(false);
        setSelectedParentForStudent(null); // Clear parent selection
        await loadParents();
      } else {
        if (result.validationErrors) {
          toast.error(result.validationErrors.join('\n'));
        } else {
          toast.error(result.error || 'Failed to create student');
        }
      }
    } catch (error: any) {
      console.error('Failed to create student:', error);
      toast.error(error?.error || 'Failed to create student');
    } finally {
      setCreatingStudent(false);
    }
  };

  // ========================================
  // Add Student Dialog Handlers (from Actions column)
  // ========================================

  const handleOpenAddStudentDialog = async (parent: ParentDto) => {
    // Set the parent who will be assigned to the new student
    setSelectedParentForStudent(parent);
    
    // Reset and open create student dialog
    setStudentFormData({
      firstName: '',
      lastName: '',
      dateOfBirth: '',
      gender: 'Male',
      enrollmentDate: new Date().toISOString().split('T')[0],
      branchId: parent.branchId, // Pre-fill with parent's branch
    });
    setStudentFormErrors({});
    setCreateStudentDialogOpen(true);
  };

  // ========================================
  // Delete Parent
  // ========================================

  const confirmDelete = async () => {
    if (!parentToDelete) return;

    try {
      const result = await apiClient.parents.deleteParent(parentToDelete.id);
      
      if (result.success) {
        await loadParents();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete parent:', error);
      toast.error(error?.error || t('deleteError'));
    } finally {
      setDeleteDialogOpen(false);
      setParentToDelete(null);
    }
  };

  // ========================================
  // Render
  // ========================================

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Users className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <div className="flex gap-2">
          <Button onClick={handleOpenCreateStudentDialog} variant="outline">
            <UserPlus className="mr-2 h-4 w-4" />
            {t('addStudent')}
          </Button>
          <Button onClick={() => handleOpenDialog()}>
            <Plus className="mr-2 h-4 w-4" />
            {t('addParent')}
          </Button>
        </div>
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
                  onChange={(value) => setFilterBranchId(value)}
                  allowAll={true}
                  placeholder={t('allBranches')}
                  filterBySelected={true}
                />
              </div>
            )}

            {/* Status Filter */}
            <div className="flex gap-2">
              <Select 
                value={filterStatus || 'all'} 
                onValueChange={(value) => setFilterStatus(value === 'all' ? '' : value)}
              >
                <SelectTrigger>
                  <SelectValue placeholder={t('allStatuses')} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">{t('allStatuses')}</SelectItem>
                  <SelectItem value="Active">{t('statusActive')}</SelectItem>
                  <SelectItem value="Inactive">{t('statusInactive')}</SelectItem>
                  <SelectItem value="Blocked">{t('statusBlocked')}</SelectItem>
                </SelectContent>
              </Select>
              
              {/* Refresh Button */}
              <Button variant="outline" size="icon" onClick={loadParents} disabled={loading}>
                <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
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
                <TableHead className={getTableHeadClass()}>{t('fatherName')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('fatherPhone')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('fatherEmail')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('parentStatus')}</TableHead>
                {hasMultipleBranches && <TableHead className={getTableHeadClass()}>{t('branch')}</TableHead>}
                <TableHead className={getTableHeadClass('text-right')}>{t('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 6 : 5} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : parents.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 6 : 5} className="text-center py-8 text-gray-500">
                    {t('noParents')}
                  </TableCell>
                </TableRow>
              ) : (
                parents.map((parent) => (
                  <TableRow key={parent.id}>
                    <TableCell>
                      <div>
                        <p className="font-medium">{parent.fatherName}</p>
                        {parent.motherName && (
                          <p className="text-sm text-gray-500">{parent.motherName}</p>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>
                      <div>
                        <p>{parent.fatherPhone}</p>
                        {parent.motherPhone && (
                          <p className="text-sm text-gray-500">{parent.motherPhone}</p>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>{parent.fatherEmail || '-'}</TableCell>
                    <TableCell>
                      <Badge variant={parent.parentStatus === 'Active' ? 'default' : parent.parentStatus === 'Blocked' ? 'destructive' : 'secondary'}>
                        {t(`status${parent.parentStatus}`)}
                      </Badge>
                    </TableCell>
                    {hasMultipleBranches && <TableCell>{parent.branchName}</TableCell>}
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleOpenAddStudentDialog(parent)}
                          title={t('addStudentToParent')}
                        >
                          <UserPlus className="h-4 w-4 text-green-600" />
                        </Button>
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleOpenDialog(parent)}
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleDeleteClick(parent)}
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
          {!loading && parents.length > 0 && (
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
                  value={String(rowsPerPage)} 
                  onValueChange={(value) => handleChangeRowsPerPage(parseInt(value))}
                >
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
                  <Button 
                    variant="outline" 
                    size="sm" 
                    onClick={() => handleChangePage(0)} 
                    disabled={page === 0}
                  >
                    {t('first')}
                  </Button>
                  <Button 
                    variant="outline" 
                    size="sm" 
                    onClick={() => handleChangePage(page - 1)} 
                    disabled={page === 0}
                  >
                    {t('previous')}
                  </Button>
                  <Button 
                    variant="outline" 
                    size="sm" 
                    onClick={() => handleChangePage(page + 1)} 
                    disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}
                  >
                    {t('next')}
                  </Button>
                  <Button 
                    variant="outline" 
                    size="sm" 
                    onClick={() => handleChangePage(Math.ceil(totalCount / rowsPerPage) - 1)} 
                    disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}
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
        <DialogContent className="sm:max-w-[600px]">
          <DialogHeader>
            <DialogTitle>
              {editingParent ? t('editParent') : t('createNewParent')}
            </DialogTitle>
          </DialogHeader>
          
          <div className="grid gap-4 py-4">
            {/* Father Name */}
            <div className="grid gap-2">
              <Label htmlFor="fatherName">{t('fatherName')} *</Label>
              <Input
                id="fatherName"
                value={formData.fatherName}
                onChange={(e) => setFormData({ ...formData, fatherName: e.target.value })}
                className={formErrors.fatherName ? 'border-red-500' : ''}
              />
              {formErrors.fatherName && (
                <p className="text-sm text-red-500">{formErrors.fatherName}</p>
              )}
            </div>

            {/* Father Phone */}
            <div className="grid gap-2">
              <Label htmlFor="fatherPhone">{t('fatherPhone')} *</Label>
              <Input
                id="fatherPhone"
                type="tel"
                value={formData.fatherPhone}
                onChange={(e) => setFormData({ ...formData, fatherPhone: e.target.value })}
                className={formErrors.fatherPhone ? 'border-red-500' : ''}
              />
              {formErrors.fatherPhone && (
                <p className="text-sm text-red-500">{formErrors.fatherPhone}</p>
              )}
            </div>

            {/* Father Email */}
            <div className="grid gap-2">
              <Label htmlFor="fatherEmail">{t('fatherEmail')} ({t('optional')})</Label>
              <Input
                id="fatherEmail"
                type="email"
                value={formData.fatherEmail}
                onChange={(e) => setFormData({ ...formData, fatherEmail: e.target.value })}
                className={formErrors.fatherEmail ? 'border-red-500' : ''}
              />
              {formErrors.fatherEmail && (
                <p className="text-sm text-red-500">{formErrors.fatherEmail}</p>
              )}
            </div>

            {/* Mother Name */}
            <div className="grid gap-2">
              <Label htmlFor="motherName">{t('motherName')} ({t('optional')})</Label>
              <Input
                id="motherName"
                value={formData.motherName}
                onChange={(e) => setFormData({ ...formData, motherName: e.target.value })}
                className={formErrors.motherName ? 'border-red-500' : ''}
              />
              {formErrors.motherName && (
                <p className="text-sm text-red-500">{formErrors.motherName}</p>
              )}
            </div>

            {/* Mother Phone */}
            <div className="grid gap-2">
              <Label htmlFor="motherPhone">{t('motherPhone')} ({t('optional')})</Label>
              <Input
                id="motherPhone"
                type="tel"
                value={formData.motherPhone}
                onChange={(e) => setFormData({ ...formData, motherPhone: e.target.value })}
                className={formErrors.motherPhone ? 'border-red-500' : ''}
              />
              {formErrors.motherPhone && (
                <p className="text-sm text-red-500">{formErrors.motherPhone}</p>
              )}
            </div>

            {/* Address */}
            <div className="grid gap-2">
              <Label htmlFor="address">{t('address')} ({t('optional')})</Label>
              <Input
                id="address"
                value={formData.address}
                onChange={(e) => setFormData({ ...formData, address: e.target.value })}
                className={formErrors.address ? 'border-red-500' : ''}
              />
              {formErrors.address && (
                <p className="text-sm text-red-500">{formErrors.address}</p>
              )}
            </div>

            {/* Status */}
            <div className="grid gap-2">
              <Label htmlFor="status">{t('parentStatus')} *</Label>
              <Select 
                value={formData.parentStatus} 
                onValueChange={(value) => setFormData({ ...formData, parentStatus: value as any })}
              >
                <SelectTrigger>
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="Active">{t('statusActive')}</SelectItem>
                  <SelectItem value="Inactive">{t('statusInactive')}</SelectItem>
                  <SelectItem value="Blocked">{t('statusBlocked')}</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Branch (only for create) */}
            {!editingParent && (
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
              {submitting ? t('saving') : (editingParent ? tCommon('save') : tCommon('create'))}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Create Student Dialog */}
      <Dialog open={createStudentDialogOpen} onOpenChange={setCreateStudentDialogOpen}>
        <DialogContent className="sm:max-w-[600px]">
          <DialogHeader>
            <DialogTitle>
              {selectedParentForStudent 
                ? `${t('createNewStudent')} - ${selectedParentForStudent.fatherName}`
                : t('createNewStudent')
              }
            </DialogTitle>
          </DialogHeader>
          
          {selectedParentForStudent && (
            <div className="mb-2 p-3 bg-green-50 border border-green-200 rounded-md">
              <p className="text-sm text-green-800">
                <span className="font-medium">{t('assigningStudentTo')}:</span> {selectedParentForStudent.fatherName}
                {selectedParentForStudent.motherName && ` / ${selectedParentForStudent.motherName}`}
              </p>
            </div>
          )}
          
          <div className="grid gap-4 py-4">
            {/* First Name */}
            <div className="grid gap-2">
              <Label htmlFor="firstName">First Name *</Label>
              <Input
                id="firstName"
                value={studentFormData.firstName}
                onChange={(e) => setStudentFormData({...studentFormData, firstName: e.target.value})}
                className={studentFormErrors.firstName ? 'border-red-500' : ''}
              />
              {studentFormErrors.firstName && (
                <p className="text-sm text-red-500">{studentFormErrors.firstName}</p>
              )}
            </div>

            {/* Last Name */}
            <div className="grid gap-2">
              <Label htmlFor="lastName">Last Name *</Label>
              <Input
                id="lastName"
                value={studentFormData.lastName}
                onChange={(e) => setStudentFormData({...studentFormData, lastName: e.target.value})}
                className={studentFormErrors.lastName ? 'border-red-500' : ''}
              />
              {studentFormErrors.lastName && (
                <p className="text-sm text-red-500">{studentFormErrors.lastName}</p>
              )}
            </div>

            {/* Date of Birth & Gender */}
            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="dateOfBirth">Date of Birth *</Label>
                <Input
                  id="dateOfBirth"
                  type="date"
                  value={studentFormData.dateOfBirth}
                  onChange={(e) => setStudentFormData({...studentFormData, dateOfBirth: e.target.value})}
                  className={studentFormErrors.dateOfBirth ? 'border-red-500' : ''}
                />
                {studentFormErrors.dateOfBirth && (
                  <p className="text-sm text-red-500">{studentFormErrors.dateOfBirth}</p>
                )}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="gender">Gender *</Label>
                <Select 
                  value={studentFormData.gender} 
                  onValueChange={(value) => setStudentFormData({...studentFormData, gender: value as 'Male' | 'Female'})}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Male">Male</SelectItem>
                    <SelectItem value="Female">Female</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>

            {/* Enrollment Date */}
            <div className="grid gap-2">
              <Label htmlFor="enrollmentDate">Enrollment Date *</Label>
              <Input
                id="enrollmentDate"
                type="date"
                value={studentFormData.enrollmentDate}
                onChange={(e) => setStudentFormData({...studentFormData, enrollmentDate: e.target.value})}
              />
            </div>

            {/* Branch */}
            <div className="grid gap-2">
              <Label htmlFor="branchId">Branch *</Label>
              <BranchSelector
                value={studentFormData.branchId}
                onChange={(value) => setStudentFormData({...studentFormData, branchId: value})}
                className={studentFormErrors.branchId ? 'border-red-500' : ''}
              />
              {studentFormErrors.branchId && (
                <p className="text-sm text-red-500">{studentFormErrors.branchId}</p>
              )}
            </div>
          </div>

          <DialogFooter>
            <Button 
              variant="outline" 
              onClick={() => {
                setCreateStudentDialogOpen(false);
                setSelectedParentForStudent(null);
              }} 
              disabled={creatingStudent}
            >
              {tCommon('cancel')}
            </Button>
            <Button onClick={handleCreateStudent} disabled={creatingStudent}>
              {creatingStudent ? 'Creating...' : tCommon('create')}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteParent')}</AlertDialogTitle>
            <AlertDialogDescription>
              {parentToDelete && t('deleteConfirm', { name: parentToDelete.fatherName })}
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
