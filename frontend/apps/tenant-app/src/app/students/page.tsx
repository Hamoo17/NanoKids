'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useLocale, useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, GraduationCap, Check, ChevronsUpDown } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Popover, PopoverContent, PopoverTrigger } from '@/components/ui/popover';
import { Command, CommandEmpty, CommandGroup, CommandInput, CommandItem, CommandList } from '@/components/ui/command';
import { Badge } from '@/components/ui/badge';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { useApiClient } from '@/lib/api-client';
import { useBranchContext } from '@/contexts/BranchContext';
import { BranchSelector } from '@/components/BranchSelector';
import type { StudentDto, CreateStudentDto, UpdateStudentDto, ParentDto, LevelDto, ClassDto, BusDto, BranchDto } from '@nanokids/api-client';

// ========================================
// Type Definitions
// ========================================

interface FormData {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: 'Male' | 'Female';
  enrollmentDate: string;
  withdrawalDate: string;
  period: 'Morning' | 'Evening' | 'FullDay';
  address: string;
  isActive: boolean;
  branchId: string;
  parentId: string;
  levelId: string;
  classId: string;
  busId: string;
}

interface FormErrors {
  [key: string]: string;
}

// ========================================
// Main Component
// ========================================

export default function StudentsPage() {
  // Translations
  const t = useTranslations('students');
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
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  
  // Pagination state
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  
  // Filter state
  const [searchTerm, setSearchTerm] = useState('');
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');
  const [filterGender, setFilterGender] = useState<string>('');
  const [filterIsActive, setFilterIsActive] = useState<boolean | ''>('');
  
  // Relationship data
  const [parents, setParents] = useState<ParentDto[]>([]);
  const [levels, setLevels] = useState<LevelDto[]>([]);
  const [classes, setClasses] = useState<ClassDto[]>([]);
  const [buses, setBuses] = useState<BusDto[]>([]);
  
  // Parent search state
  const [parentComboboxOpen, setParentComboboxOpen] = useState(false);
  
  // Dialog state
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingStudent, setEditingStudent] = useState<StudentDto | null>(null);
  const [formData, setFormData] = useState<FormData>({
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    gender: 'Male',
    enrollmentDate: new Date().toISOString().split('T')[0],
    withdrawalDate: '',
    period: 'FullDay',
    address: '',
    isActive: true,
    branchId: '',
    parentId: '',
    levelId: '',
    classId: '',
    busId: '',
  });
  const [formErrors, setFormErrors] = useState<FormErrors>({});
  const [submitting, setSubmitting] = useState(false);

  // Delete confirmation state
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [studentToDelete, setStudentToDelete] = useState<StudentDto | null>(null);

  // ========================================
  // Data Loading
  // ========================================

  const loadStudents = async () => {
    try {
      setLoading(true);
      const result = await apiClient.students.getStudents({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
        gender: filterGender || undefined,
        isActive: filterIsActive === '' ? undefined : filterIsActive,
      });

      if (result.success && result.data) {
        setStudents(result.data.items);
        setTotalCount(result.data.totalCount);
      } else {
        console.error('Failed to load students:', result.error);
      }
    } catch (error) {
      console.error('Failed to load students:', error);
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

  const loadRelationships = async () => {
    try {
      // Load parents
      const parentsResult = await apiClient.parents.getParents({ pageSize: 1000 });
      if (parentsResult.success && parentsResult.data) {
        setParents(parentsResult.data.items);
      }

      // Load levels
      const levelsResult = await apiClient.levels.getLevels({ pageSize: 1000 });
      if (levelsResult.success && levelsResult.data) {
        setLevels(levelsResult.data.items);
      }

      // Load classes
      const classesResult = await apiClient.classes.getClasses({ pageSize: 1000 });
      if (classesResult.success && classesResult.data) {
        setClasses(classesResult.data.items);
      }

      // Load buses
      const busesResult = await apiClient.buses.getBuses({ pageSize: 1000 });
      if (busesResult.success && busesResult.data) {
        setBuses(busesResult.data.items);
      }
    } catch (error) {
      console.error('Failed to load relationships:', error);
    }
  };

  useEffect(() => {
    loadBranches();
    loadRelationships();
    // Sync filter with context on mount
    if (isAllBranchesSelected || selectedBranches.length > 1) {
      setFilterBranchId('__all__');
    } else if (selectedBranches.length === 1) {
      setFilterBranchId(selectedBranches[0]);
    }
  }, []);

  useEffect(() => {
    loadStudents();
  }, [page, rowsPerPage, searchTerm, filterBranchId, filterGender, filterIsActive]);

  // Refresh data when branch selection changes
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadBranches();
      loadStudents();
    }, 2000);

    return () => clearTimeout(timer);
  }, [selectedBranches]);

  useEffect(() => {
    loadRelationships();
  }, []);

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

  const handleOpenDialog = (student?: StudentDto) => {
    if (student) {
      // Edit mode
      setEditingStudent(student);
      setFormData({
        firstName: student.firstName,
        lastName: student.lastName,
        dateOfBirth: student.dateOfBirth.split('T')[0],
        gender: student.gender as 'Male' | 'Female',
        enrollmentDate: student.enrollmentDate ? student.enrollmentDate.split('T')[0] : '',
        withdrawalDate: student.withdrawalDate ? student.withdrawalDate.split('T')[0] : '',
        period: (student.period as 'Morning' | 'Evening' | 'FullDay') || 'FullDay',
        address: student.address || '',
        isActive: student.isActive,
        branchId: student.branchId,
        parentId: student.parentId || '',
        levelId: student.levelId || '',
        classId: student.classId || '',
        busId: student.busId || '',
      });
    } else {
      // Create mode - auto-select single branch if only one selected
      const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
      const autoSelectedBranch = !isAllBranchesSelected && actualSelectedBranches.length === 1 
        ? actualSelectedBranches[0] 
        : '';
      
      setEditingStudent(null);
      setFormData({
        firstName: '',
        lastName: '',
        dateOfBirth: '',
        gender: 'Male',
        enrollmentDate: new Date().toISOString().split('T')[0],
        withdrawalDate: '',
        period: 'FullDay',
        address: '',
        isActive: true,
        branchId: autoSelectedBranch,
        parentId: '',
        levelId: '',
        classId: '',
        busId: '',
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingStudent(null);
    setFormErrors({});
  };

  // ========================================
  // Form Validation
  // ========================================

  const validateForm = (): boolean => {
    const errors: FormErrors = {};

    // First name validation
    if (!formData.firstName.trim()) {
      errors.firstName = t('firstNameRequired');
    } else if (formData.firstName.length > 128) {
      errors.firstName = t('firstNameMaxLength');
    }

    // Last name validation
    if (!formData.lastName.trim()) {
      errors.lastName = t('lastNameRequired');
    } else if (formData.lastName.length > 128) {
      errors.lastName = t('lastNameMaxLength');
    }

    // Date of birth validation
    if (!formData.dateOfBirth) {
      errors.dateOfBirth = t('dateOfBirthRequired');
    } else {
      const birthDate = new Date(formData.dateOfBirth);
      const today = new Date();
      const age = today.getFullYear() - birthDate.getFullYear();
      if (age < 0 || age > 10) {
        errors.dateOfBirth = t('dateOfBirthInvalid');
      }
    }

    // Gender validation
    if (!formData.gender) {
      errors.gender = t('genderRequired');
    }

    // Enrollment date validation
    if (!formData.enrollmentDate) {
      errors.enrollmentDate = t('enrollmentDateRequired');
    }

    // Address validation
    if (formData.address && formData.address.length > 512) {
      errors.address = t('addressMaxLength');
    }

    // Parent validation (required)
    if (!formData.parentId) {
      errors.parentId = t('parentRequired');
    }

    // Branch validation (only for create)
    if (!editingStudent && !formData.branchId) {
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

      if (editingStudent) {
        // UPDATE
        const updateData: UpdateStudentDto = {
          firstName: formData.firstName,
          lastName: formData.lastName,
          dateOfBirth: formData.dateOfBirth,
          gender: formData.gender,
          enrollmentDate: formData.enrollmentDate,
          withdrawalDate: formData.withdrawalDate || undefined,
          period: formData.period,
          address: formData.address || undefined,
          isActive: formData.isActive,
          parentId: formData.parentId || undefined,
          levelId: formData.levelId || undefined,
          classId: formData.classId || undefined,
          busId: formData.busId || undefined,
        };

        const result = await apiClient.students.updateStudent(editingStudent.id, updateData);
        
        if (result.success) {
          await loadStudents();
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
        const createData: CreateStudentDto = {
          firstName: formData.firstName,
          lastName: formData.lastName,
          dateOfBirth: formData.dateOfBirth,
          gender: formData.gender,
          enrollmentDate: formData.enrollmentDate,
          period: formData.period,
          address: formData.address || undefined,
          isActive: formData.isActive,
          branchId: formData.branchId,
          parentId: formData.parentId || undefined,
          levelId: formData.levelId || undefined,
          classId: formData.classId || undefined,
          busId: formData.busId || undefined,
        };

        const result = await apiClient.students.createStudent(createData);
        
        if (result.success) {
          await loadStudents();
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
      console.error('Failed to save student:', error);
      toast.error(error?.error || t(editingStudent ? 'updateError' : 'createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (student: StudentDto) => {
    setStudentToDelete(student);
    setDeleteDialogOpen(true);
  };

  const confirmDelete = async () => {
    if (!studentToDelete) return;

    try {
      const result = await apiClient.students.deleteStudent(studentToDelete.id);
      
      if (result.success) {
        await loadStudents();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete student:', error);
      toast.error(error?.error || t('deleteError'));
    } finally {
      setDeleteDialogOpen(false);
      setStudentToDelete(null);
    }
  };

  // Calculate age
  const calculateAge = (dateOfBirth: string): number => {
    const birthDate = new Date(dateOfBirth);
    const today = new Date();
    let age = today.getFullYear() - birthDate.getFullYear();
    const monthDiff = today.getMonth() - birthDate.getMonth();
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < birthDate.getDate())) {
      age--;
    }
    return age;
  };

  // ========================================
  // Render
  // ========================================

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <GraduationCap className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addStudent')}
        </Button>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="pt-6">
          <div className={`grid grid-cols-1 gap-4 ${hasMultipleBranches ? 'md:grid-cols-5' : 'md:grid-cols-4'}`}>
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

            {/* Gender Filter */}
            <div>
              <Select 
                value={filterGender || 'all'} 
                onValueChange={(value) => setFilterGender(value === 'all' ? '' : value)}
              >
                <SelectTrigger>
                  <SelectValue placeholder={t('allGenders')} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">{t('allGenders')}</SelectItem>
                  <SelectItem value="Male">{t('genderMale')}</SelectItem>
                  <SelectItem value="Female">{t('genderFemale')}</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Active Status & Refresh */}
            <div className="flex gap-2">
              <Select 
                value={filterIsActive === '' ? 'all' : String(filterIsActive)} 
                onValueChange={(value) => setFilterIsActive(value === 'all' ? '' : value === 'true')}
              >
                <SelectTrigger>
                  <SelectValue placeholder={t('allStatuses')} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">{t('allStatuses')}</SelectItem>
                  <SelectItem value="true">{tCommon('active')}</SelectItem>
                  <SelectItem value="false">{tCommon('inactive')}</SelectItem>
                </SelectContent>
              </Select>
              
              {/* Refresh Button */}
              <Button variant="outline" size="icon" onClick={loadStudents} disabled={loading}>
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
                <TableHead className={getTableHeadClass()}>{t('firstName')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('lastName')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('dateOfBirth')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('gender')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('parent')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('class')}</TableHead>
                {hasMultipleBranches && <TableHead className={getTableHeadClass()}>{t('branch')}</TableHead>}
                <TableHead className={getTableHeadClass()}>{t('isActive')}</TableHead>
                <TableHead className={getTableHeadClass('text-right')}>{t('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 9 : 8} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : students.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 9 : 8} className="text-center py-8 text-gray-500">
                    {t('noStudents')}
                  </TableCell>
                </TableRow>
              ) : (
                students.map((student) => (
                  <TableRow key={student.id}>
                    <TableCell className="font-medium">{student.firstName}</TableCell>
                    <TableCell>{student.lastName}</TableCell>
                    <TableCell>
                      <div>
                        <p>{new Date(student.dateOfBirth).toLocaleDateString()}</p>
                        <p className="text-sm text-gray-500">
                          {t('ageYears', { age: calculateAge(student.dateOfBirth) })}
                        </p>
                      </div>
                    </TableCell>
                    <TableCell>{t(`gender${student.gender}`)}</TableCell>
                    <TableCell>{student.parentName || '-'}</TableCell>
                    <TableCell>{student.className || '-'}</TableCell>
                    {hasMultipleBranches && <TableCell>{student.branchName}</TableCell>}
                    <TableCell>
                      <Badge variant={student.isActive ? 'default' : 'secondary'}>
                        {student.isActive ? tCommon('active') : tCommon('inactive')}
                      </Badge>
                    </TableCell>
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleOpenDialog(student)}
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleDeleteClick(student)}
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
          {!loading && students.length > 0 && (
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
        <DialogContent className="sm:max-w-[700px] max-h-[90vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle>
              {editingStudent ? t('editStudent') : t('createNewStudent')}
            </DialogTitle>
          </DialogHeader>
          
          <div className="grid gap-4 py-4">
            {/* First Name & Last Name */}
            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="firstName">{t('firstName')} *</Label>
                <Input
                  id="firstName"
                  value={formData.firstName}
                  onChange={(e) => setFormData({ ...formData, firstName: e.target.value })}
                  className={formErrors.firstName ? 'border-red-500' : ''}
                />
                {formErrors.firstName && (
                  <p className="text-sm text-red-500">{formErrors.firstName}</p>
                )}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="lastName">{t('lastName')} *</Label>
                <Input
                  id="lastName"
                  value={formData.lastName}
                  onChange={(e) => setFormData({ ...formData, lastName: e.target.value })}
                  className={formErrors.lastName ? 'border-red-500' : ''}
                />
                {formErrors.lastName && (
                  <p className="text-sm text-red-500">{formErrors.lastName}</p>
                )}
              </div>
            </div>

            {/* Date of Birth & Gender */}
            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="dateOfBirth">{t('dateOfBirth')} *</Label>
                <Input
                  id="dateOfBirth"
                  type="date"
                  value={formData.dateOfBirth}
                  onChange={(e) => setFormData({ ...formData, dateOfBirth: e.target.value })}
                  className={formErrors.dateOfBirth ? 'border-red-500' : ''}
                />
                {formErrors.dateOfBirth && (
                  <p className="text-sm text-red-500">{formErrors.dateOfBirth}</p>
                )}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="gender">{t('gender')} *</Label>
                <Select 
                  value={formData.gender} 
                  onValueChange={(value) => setFormData({ ...formData, gender: value as any })}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Male">{t('genderMale')}</SelectItem>
                    <SelectItem value="Female">{t('genderFemale')}</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>

            {/* Enrollment Date & Period */}
            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="enrollmentDate">{t('enrollmentDate')} *</Label>
                <Input
                  id="enrollmentDate"
                  type="date"
                  value={formData.enrollmentDate}
                  onChange={(e) => setFormData({ ...formData, enrollmentDate: e.target.value })}
                  className={formErrors.enrollmentDate ? 'border-red-500' : ''}
                />
                {formErrors.enrollmentDate && (
                  <p className="text-sm text-red-500">{formErrors.enrollmentDate}</p>
                )}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="period">{t('period')} *</Label>
                <Select 
                  value={formData.period} 
                  onValueChange={(value) => setFormData({ ...formData, period: value as any })}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Morning">{t('periodMorning')}</SelectItem>
                    <SelectItem value="Evening">{t('periodEvening')}</SelectItem>
                    <SelectItem value="FullDay">{t('periodFullDay')}</SelectItem>
                  </SelectContent>
                </Select>
              </div>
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

            {/* Parent & Level */}
            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="parentId">{t('parent')} *</Label>
                <Popover open={parentComboboxOpen} onOpenChange={setParentComboboxOpen}>
                  <PopoverTrigger asChild>
                    <Button
                      variant="outline"
                      role="combobox"
                      aria-expanded={parentComboboxOpen}
                      className={`w-full justify-between ${formErrors.parentId ? 'border-red-500' : ''}`}
                    >
                      {(() => {
                        const selectedParent = parents.find((parent) => parent.id === formData.parentId);
                        if (selectedParent) {
                          return `${selectedParent.fatherName}${selectedParent.motherName ? ' / ' + selectedParent.motherName : ''}`;
                        }
                        return t('selectParent');
                      })()}
                      <ChevronsUpDown className="ml-2 h-4 w-4 shrink-0 opacity-50" />
                    </Button>
                  </PopoverTrigger>
                  <PopoverContent className="w-[400px] p-0">
                    <Command>
                      <CommandInput placeholder={t('searchParent')} />
                      <CommandList>
                        <CommandEmpty>{t('noParentsFound')}</CommandEmpty>
                        <CommandGroup>
                          {parents.map((parent) => {
                            const parentFullName = `${parent.fatherName}${parent.motherName ? ' / ' + parent.motherName : ''}`;
                            return (
                              <CommandItem
                                key={parent.id}
                                value={parentFullName}
                                onSelect={() => {
                                  setFormData({ ...formData, parentId: parent.id });
                                  setParentComboboxOpen(false);
                                }}
                              >
                                <Check
                                  className={`mr-2 h-4 w-4 ${
                                    formData.parentId === parent.id ? 'opacity-100' : 'opacity-0'
                                  }`}
                                />
                                <div className="flex flex-col">
                                  <span className="font-medium">{parent.fatherName}</span>
                                  {parent.motherName && (
                                    <span className="text-sm text-gray-500">{parent.motherName}</span>
                                  )}
                                  {parent.fatherEmail && (
                                    <span className="text-xs text-gray-400">{parent.fatherEmail}</span>
                                  )}
                                </div>
                              </CommandItem>
                            );
                          })}
                        </CommandGroup>
                      </CommandList>
                    </Command>
                  </PopoverContent>
                </Popover>
                {formErrors.parentId && (
                  <p className="text-sm text-red-500 mt-1">{formErrors.parentId}</p>
                )}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="levelId">{t('level')} ({t('optional')})</Label>
                <Select 
                  value={formData.levelId || 'none'} 
                  onValueChange={(value) => setFormData({ ...formData, levelId: value === 'none' ? '' : value })}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="none">{t('allLevels')}</SelectItem>
                    {levels.map((level) => (
                      <SelectItem key={level.id} value={level.id}>
                        {level.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
            </div>

            {/* Class & Bus */}
            <div className="grid grid-cols-2 gap-4">
              <div className="grid gap-2">
                <Label htmlFor="classId">{t('class')} ({t('optional')})</Label>
                <Select 
                  value={formData.classId || 'none'} 
                  onValueChange={(value) => setFormData({ ...formData, classId: value === 'none' ? '' : value })}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="none">{t('allClasses')}</SelectItem>
                    {classes.map((cls) => (
                      <SelectItem key={cls.id} value={cls.id}>
                        {cls.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>

              <div className="grid gap-2">
                <Label htmlFor="busId">{t('bus')} ({t('optional')})</Label>
                <Select 
                  value={formData.busId || 'none'} 
                  onValueChange={(value) => setFormData({ ...formData, busId: value === 'none' ? '' : value })}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="none">{t('allBuses')}</SelectItem>
                    {buses.map((bus) => (
                      <SelectItem key={bus.id} value={bus.id}>
                        {bus.busName}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
            </div>

            {/* Branch (only for create) */}
            {!editingStudent && (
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

            {/* Active Status */}
            <div className="flex items-center gap-2">
              <input
                type="checkbox"
                id="isActive"
                checked={formData.isActive}
                onChange={(e) => setFormData({ ...formData, isActive: e.target.checked })}
                className="h-4 w-4"
              />
              <Label htmlFor="isActive">{t('isActive')}</Label>
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={handleCloseDialog} disabled={submitting}>
              {tCommon('cancel')}
            </Button>
            <Button onClick={handleSubmit} disabled={submitting}>
              {submitting ? t('saving') : (editingStudent ? tCommon('save') : tCommon('create'))}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteStudent')}</AlertDialogTitle>
            <AlertDialogDescription>
              {studentToDelete && t('deleteConfirm', { name: `${studentToDelete.firstName} ${studentToDelete.lastName}` })}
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
