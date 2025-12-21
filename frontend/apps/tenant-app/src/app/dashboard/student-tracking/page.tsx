'use client';

import { useEffect, useState, FormEvent } from 'react';
import { useRouter } from 'next/navigation';
import { useTranslations, useLocale } from 'next-intl';
import { toast } from 'sonner';
import type { 
  StudentDailyTrackingDto, 
  CreateStudentDailyTrackingDto, 
  UpdateStudentDailyTrackingDto,
  StudentDto 
} from '@nanokids/api-client';
import { Plus, Search, Edit2, Trash2, Calendar, ClipboardList } from 'lucide-react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { 
  AlertDialog, 
  AlertDialogAction, 
  AlertDialogCancel, 
  AlertDialogContent, 
  AlertDialogDescription, 
  AlertDialogFooter, 
  AlertDialogHeader, 
  AlertDialogTitle 
} from '@/components/ui/alert-dialog';
import { useBranchContext } from '@/contexts/BranchContext';
import { useApiClient } from '@/lib/api-client';

type AttendanceStatus = 'Present' | 'Absent' | 'Late' | 'Excused';

export default function StudentDailyTrackingPage() {
  const t = useTranslations('studentTracking');
  const tCommon = useTranslations('common');
  const locale = useLocale();
  
  // Helper function for RTL text alignment
  const getTableHeadClass = (baseClass = '') => {
    const arabicClass = locale === 'ar' ? 'text-align-last-right' : '';
    return baseClass ? `${baseClass} ${arabicClass}` : arabicClass;
  };
  
  const router = useRouter();
  const { selectedBranches, hasMultipleBranches, isAllBranchesSelected } = useBranchContext();
  const selectedBranchId = selectedBranches.includes('__all__') ? undefined : selectedBranches[0];
  const apiClient = useApiClient();

  const [trackings, setTrackings] = useState<StudentDailyTrackingDto[]>([]);
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState('');
  const [filterStudentId, setFilterStudentId] = useState<string>('');
  const [filterDate, setFilterDate] = useState<string>('');
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(25);
  const [totalCount, setTotalCount] = useState(0);

  const [isCreateDialogOpen, setIsCreateDialogOpen] = useState(false);
  const [isEditDialogOpen, setIsEditDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [selectedTracking, setSelectedTracking] = useState<StudentDailyTrackingDto | null>(null);

  const [formData, setFormData] = useState<CreateStudentDailyTrackingDto>({
    studentId: '',
    trackingDate: new Date().toISOString().split('T')[0],
    attendanceStatus: 'Present' as AttendanceStatus,
    checkInTime: '',
    checkOutTime: '',
    meals: '',
    medicine: '',
    activities: '',
    toiletVisits: '',
    mood: '',
    behavior: '',
    waterTakenCount: 0,
    napTime: '',
    notes: '',
    branchId: selectedBranchId || ''
  });

  const [formErrors, setFormErrors] = useState<Record<string, string>>({});

  useEffect(() => {
    const token = localStorage.getItem('tenant_token');
    const userStr = localStorage.getItem('tenant_user');

    if (!token || !userStr) {
      router.push('/login');
      return;
    }

    loadStudents();
  }, [router]);

  useEffect(() => {
    loadTrackings();
  }, [page, rowsPerPage, searchTerm, filterStudentId, filterDate, selectedBranchId]);

  const loadStudents = async () => {
    try {
      const result = await apiClient.students.getStudents({
        pageNumber: 1,
        pageSize: 1000,
        branchId: selectedBranchId || undefined,
        isActive: true
      });

      if (result.success && result.data) {
        setStudents(result.data.items);
      } else {
        console.error('Failed to load students:', result.error || 'Unknown error');
        setStudents([]);
      }
    } catch (err: any) {
      const errorMessage = err?.error || err?.message || JSON.stringify(err) || 'An unexpected error occurred';
      console.error('Failed to load students:', errorMessage);
      setStudents([]);
    }
  };

  const loadTrackings = async () => {
    try {
      setLoading(true);
      const result = await apiClient.studentDailyTracking.getStudentDailyTrackings({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        branchId: selectedBranchId || undefined,
        studentId: filterStudentId || undefined,
        trackingDate: filterDate || undefined,
        searchTerm: searchTerm || undefined
      });

      if (result.success && result.data) {
        setTrackings(result.data.items);
        setTotalCount(result.data.totalCount);
      } else {
        console.error('Failed to load trackings:', result.error);
      }
    } catch (err: any) {
      console.error('Failed to load trackings:', err);
    } finally {
      setLoading(false);
    }
  };

  const validateForm = (): boolean => {
    const errors: Record<string, string> = {};

    if (!formData.studentId.trim()) {
      errors.studentId = t('studentRequired');
    }

    if (!formData.trackingDate) {
      errors.trackingDate = t('dateRequired');
    }

    if (!formData.attendanceStatus) {
      errors.attendanceStatus = t('attendanceRequired');
    }

    if (formData.waterTakenCount < 0) {
      errors.waterTakenCount = t('waterCountNegative');
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleCreateSubmit = async (e: FormEvent) => {
    e.preventDefault();

    if (!validateForm()) return;

    try {
      const result = await apiClient.studentDailyTracking.createStudentDailyTracking({
        ...formData,
        branchId: selectedBranchId || ''
      });

      if (result.success) {
        setIsCreateDialogOpen(false);
        resetForm();
        loadTrackings();
        toast.success(t('createSuccess'));
      } else {
        if (result.validationErrors) {
          toast.error(result.validationErrors.join('\n'));
        } else {
          toast.error(result.error || t('createError'));
        }
      }
    } catch (err: any) {
      toast.error(err.error || t('createError'));
    }
  };

  const handleEditSubmit = async (e: FormEvent) => {
    e.preventDefault();

    if (!selectedTracking || !validateForm()) return;

    try {
      const updateDto: UpdateStudentDailyTrackingDto = {
        attendanceStatus: formData.attendanceStatus,
        checkInTime: formData.checkInTime,
        checkOutTime: formData.checkOutTime,
        meals: formData.meals,
        medicine: formData.medicine,
        activities: formData.activities,
        toiletVisits: formData.toiletVisits,
        mood: formData.mood,
        behavior: formData.behavior,
        waterTakenCount: formData.waterTakenCount,
        napTime: formData.napTime,
        notes: formData.notes
      };

      const result = await apiClient.studentDailyTracking.updateStudentDailyTracking(
        selectedTracking.id,
        updateDto
      );

      if (result.success) {
        setIsEditDialogOpen(false);
        setSelectedTracking(null);
        resetForm();
        loadTrackings();
        toast.success(t('updateSuccess'));
      } else {
        if (result.validationErrors) {
          toast.error(result.validationErrors.join('\n'));
        } else {
          toast.error(result.error || t('updateError'));
        }
      }
    } catch (err: any) {
      toast.error(err.error || t('updateError'));
    }
  };

  const handleDelete = async () => {
    if (!selectedTracking) return;

    try {
      const result = await apiClient.studentDailyTracking.deleteStudentDailyTracking(selectedTracking.id);

      if (result.success) {
        setIsDeleteDialogOpen(false);
        setSelectedTracking(null);
        loadTrackings();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (err: any) {
      toast.error(err.error || t('deleteError'));
    } finally {
      setIsDeleteDialogOpen(false);
      setSelectedTracking(null);
    }
  };

  const openCreateDialog = () => {
    resetForm();
    setIsCreateDialogOpen(true);
  };

  const openEditDialog = (tracking: StudentDailyTrackingDto) => {
    setSelectedTracking(tracking);
    setFormData({
      studentId: tracking.studentId,
      trackingDate: tracking.trackingDate.split('T')[0],
      attendanceStatus: tracking.attendanceStatus as AttendanceStatus,
      checkInTime: tracking.checkInTime || '',
      checkOutTime: tracking.checkOutTime || '',
      meals: tracking.meals || '',
      medicine: tracking.medicine || '',
      activities: tracking.activities || '',
      toiletVisits: tracking.toiletVisits || '',
      mood: tracking.mood || '',
      behavior: tracking.behavior || '',
      waterTakenCount: tracking.waterTakenCount,
      napTime: tracking.napTime || '',
      notes: tracking.notes || '',
      branchId: tracking.branchId
    });
    setFormErrors({});
    setIsEditDialogOpen(true);
  };

  const openDeleteDialog = (tracking: StudentDailyTrackingDto) => {
    setSelectedTracking(tracking);
    setIsDeleteDialogOpen(true);
  };

  const resetForm = () => {
    setFormData({
      studentId: '',
      trackingDate: new Date().toISOString().split('T')[0],
      attendanceStatus: 'Present' as AttendanceStatus,
      checkInTime: '',
      checkOutTime: '',
      meals: '',
      medicine: '',
      activities: '',
      toiletVisits: '',
      mood: '',
      behavior: '',
      waterTakenCount: 0,
      napTime: '',
      notes: '',
      branchId: selectedBranchId || ''
    });
    setFormErrors({});
  };

  const getAttendanceBadgeVariant = (status: string) => {
    switch (status) {
      case 'Present': return 'default';
      case 'Late': return 'secondary';
      case 'Absent': return 'destructive';
      case 'Excused': return 'outline';
      default: return 'default';
    }
  };

  if (loading && trackings.length === 0) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="text-center">
          <div className="text-lg font-medium">{tCommon('loading')}</div>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <ClipboardList className="h-8 w-8 text-green-600" />
          <h2 className="text-3xl font-bold">{t('title')}</h2>
        </div>
        <Button onClick={openCreateDialog}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addTracking')}
        </Button>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>{t('filters')}</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <Label htmlFor="search">{tCommon('search')}</Label>
              <div className="relative">
                <Search className="absolute left-3 top-3 h-4 w-4 text-gray-400" />
                <Input
                  id="search"
                  placeholder={t('searchPlaceholder')}
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="pl-10"
                />
              </div>
            </div>
            <div>
              <Label htmlFor="filterStudent">{t('filterByStudent')}</Label>
              <Select 
                value={filterStudentId || '__all__'} 
                onValueChange={(val) => setFilterStudentId(val === '__all__' ? '' : val)}
              >
                <SelectTrigger id="filterStudent">
                  <SelectValue placeholder={t('allStudents')} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="__all__">{t('allStudents')}</SelectItem>
                  {students.map((student) => (
                    <SelectItem key={student.id} value={student.id}>
                      {student.firstName} {student.lastName}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div>
              <Label htmlFor="filterDate">{t('filterByDate')}</Label>
              <Input
                id="filterDate"
                type="date"
                value={filterDate}
                onChange={(e) => setFilterDate(e.target.value)}
              />
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardContent className="pt-6">
          <div className="overflow-x-auto">
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead className={getTableHeadClass()}>{t('date')}</TableHead>
                  <TableHead className={getTableHeadClass()}>{t('student')}</TableHead>
                  <TableHead className={getTableHeadClass()}>{t('attendance')}</TableHead>
                  <TableHead className={getTableHeadClass()}>{t('checkIn')}</TableHead>
                  <TableHead className={getTableHeadClass()}>{t('checkOut')}</TableHead>
                  <TableHead className={getTableHeadClass()}>{t('meals')}</TableHead>
                  <TableHead className={getTableHeadClass()}>{t('water')}</TableHead>
                  <TableHead className={getTableHeadClass()}>{t('napTime')}</TableHead>
                  <TableHead className={getTableHeadClass('text-right')}>{tCommon('actions')}</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {trackings.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={9} className="text-center py-8 text-gray-500">
                      {t('noTrackings')}
                    </TableCell>
                  </TableRow>
                ) : (
                  trackings.map((tracking) => (
                    <TableRow key={tracking.id}>
                      <TableCell>
                        {new Date(tracking.trackingDate).toLocaleDateString()}
                      </TableCell>
                      <TableCell className="font-medium">{tracking.studentName}</TableCell>
                      <TableCell>
                        <Badge variant={getAttendanceBadgeVariant(tracking.attendanceStatus)}>
                          {tracking.attendanceStatus}
                        </Badge>
                      </TableCell>
                      <TableCell>{tracking.checkInTime || '-'}</TableCell>
                      <TableCell>{tracking.checkOutTime || '-'}</TableCell>
                      <TableCell className="max-w-[200px] truncate">
                        {tracking.meals || '-'}
                      </TableCell>
                      <TableCell>{tracking.waterTakenCount} {t('cups')}</TableCell>
                      <TableCell>{tracking.napTime || '-'}</TableCell>
                      <TableCell className="text-right">
                        <div className="flex justify-end gap-2">
                          <Button
                            variant="ghost"
                            size="sm"
                            onClick={() => openEditDialog(tracking)}
                          >
                            <Edit2 className="h-4 w-4" />
                          </Button>
                          <Button
                            variant="ghost"
                            size="sm"
                            onClick={() => openDeleteDialog(tracking)}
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
          </div>

          {Math.ceil(totalCount / rowsPerPage) > 1 && (
            <div className="flex items-center justify-between mt-4">
              <div className="text-sm text-gray-700">
                {t('showingResults', {
                  from: page * rowsPerPage + 1,
                  to: Math.min((page + 1) * rowsPerPage, totalCount),
                  total: totalCount
                })}
              </div>
              <div className="flex gap-2">
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => setPage(Math.max(0, page - 1))}
                  disabled={page === 0}
                >
                  {t('previous')}
                </Button>
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => setPage(Math.min(Math.ceil(totalCount / rowsPerPage) - 1, page + 1))}
                  disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}
                >
                  {t('next')}
                </Button>
              </div>
            </div>
          )}
        </CardContent>
      </Card>

      {/* Create Dialog */}
      <Dialog open={isCreateDialogOpen} onOpenChange={setIsCreateDialogOpen}>
        <DialogContent className="sm:max-w-[700px] max-h-[90vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle>{t('addTracking')}</DialogTitle>
          </DialogHeader>
          <form onSubmit={handleCreateSubmit} className="space-y-6">
            {/* Basic Information */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">{t('basicInfo')}</h3>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div>
                  <Label htmlFor="create-student">{t('student')} *</Label>
                  <Select
                    value={formData.studentId}
                    onValueChange={(value) => setFormData({ ...formData, studentId: value })}
                  >
                    <SelectTrigger id="create-student" className={formErrors.studentId ? 'border-red-500' : ''}>
                      <SelectValue placeholder={t('selectStudent')} />
                    </SelectTrigger>
                    <SelectContent>
                      {students.map((student) => (
                        <SelectItem key={student.id} value={student.id}>
                          {student.firstName} {student.lastName}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                  {formErrors.studentId && (
                    <p className="text-sm text-red-600 mt-1">{formErrors.studentId}</p>
                  )}
                </div>

                <div>
                  <Label htmlFor="create-date">{t('date')} *</Label>
                  <Input
                    id="create-date"
                    type="date"
                    value={formData.trackingDate}
                    onChange={(e) => setFormData({ ...formData, trackingDate: e.target.value })}
                    className={formErrors.trackingDate ? 'border-red-500' : ''}
                  />
                  {formErrors.trackingDate && (
                    <p className="text-sm text-red-600 mt-1">{formErrors.trackingDate}</p>
                  )}
                </div>

                <div>
                  <Label htmlFor="create-attendance">{t('attendanceStatus')} *</Label>
                  <Select
                    value={formData.attendanceStatus}
                    onValueChange={(value) => setFormData({ ...formData, attendanceStatus: value as AttendanceStatus })}
                  >
                    <SelectTrigger id="create-attendance" className={formErrors.attendanceStatus ? 'border-red-500' : ''}>
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="Present">{t('present')}</SelectItem>
                      <SelectItem value="Absent">{t('absent')}</SelectItem>
                      <SelectItem value="Late">{t('late')}</SelectItem>
                      <SelectItem value="Excused">{t('excused')}</SelectItem>
                    </SelectContent>
                  </Select>
                  {formErrors.attendanceStatus && (
                    <p className="text-sm text-red-600 mt-1">{formErrors.attendanceStatus}</p>
                  )}
                </div>
              </div>
            </div>

            {/* Time Tracking */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">{t('timeTracking')}</h3>
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                <div>
                  <Label htmlFor="create-checkin">{t('checkIn')}</Label>
                  <Input
                    id="create-checkin"
                    type="time"
                    value={formData.checkInTime}
                    onChange={(e) => setFormData({ ...formData, checkInTime: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="create-checkout">{t('checkOut')}</Label>
                  <Input
                    id="create-checkout"
                    type="time"
                    value={formData.checkOutTime}
                    onChange={(e) => setFormData({ ...formData, checkOutTime: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="create-naptime">{t('napTime')}</Label>
                  <Input
                    id="create-naptime"
                    type="time"
                    value={formData.napTime}
                    onChange={(e) => setFormData({ ...formData, napTime: e.target.value })}
                  />
                </div>
              </div>
            </div>

            {/* Daily Care */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">{t('dailyCare')}</h3>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div>
                  <Label htmlFor="create-meals">{t('meals')}</Label>
                  <Input
                    id="create-meals"
                    placeholder={t('mealsPlaceholder')}
                    value={formData.meals}
                    onChange={(e) => setFormData({ ...formData, meals: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="create-medicine">{t('medicine')}</Label>
                  <Input
                    id="create-medicine"
                    placeholder={t('medicinePlaceholder')}
                    value={formData.medicine}
                    onChange={(e) => setFormData({ ...formData, medicine: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="create-activities">{t('activities')}</Label>
                  <Input
                    id="create-activities"
                    placeholder={t('activitiesPlaceholder')}
                    value={formData.activities}
                    onChange={(e) => setFormData({ ...formData, activities: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="create-toilet">{t('toiletVisits')}</Label>
                  <Input
                    id="create-toilet"
                    placeholder={t('toiletPlaceholder')}
                    value={formData.toiletVisits}
                    onChange={(e) => setFormData({ ...formData, toiletVisits: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="create-water">{t('waterTaken')}</Label>
                  <Input
                    id="create-water"
                    type="number"
                    min="0"
                    value={formData.waterTakenCount}
                    onChange={(e) => setFormData({ ...formData, waterTakenCount: parseInt(e.target.value) || 0 })}
                    className={formErrors.waterTakenCount ? 'border-red-500' : ''}
                  />
                  {formErrors.waterTakenCount && (
                    <p className="text-sm text-red-600 mt-1">{formErrors.waterTakenCount}</p>
                  )}
                </div>
              </div>
            </div>

            {/* Observations */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">{t('observations')}</h3>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div>
                  <Label htmlFor="create-mood">{t('mood')}</Label>
                  <Input
                    id="create-mood"
                    placeholder={t('moodPlaceholder')}
                    value={formData.mood}
                    onChange={(e) => setFormData({ ...formData, mood: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="create-behavior">{t('behavior')}</Label>
                  <Input
                    id="create-behavior"
                    placeholder={t('behaviorPlaceholder')}
                    value={formData.behavior}
                    onChange={(e) => setFormData({ ...formData, behavior: e.target.value })}
                  />
                </div>

                <div className="sm:col-span-2">
                  <Label htmlFor="create-notes">{t('notes')}</Label>
                  <textarea
                    id="create-notes"
                    className="w-full px-3 py-2 border rounded-md min-h-[100px]"
                    placeholder={t('notesPlaceholder')}
                    value={formData.notes}
                    onChange={(e) => setFormData({ ...formData, notes: e.target.value })}
                  />
                </div>
              </div>
            </div>

            <DialogFooter>
              <Button type="button" variant="outline" onClick={() => setIsCreateDialogOpen(false)}>
                {tCommon('cancel')}
              </Button>
              <Button type="submit">{tCommon('create')}</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Edit Dialog */}
      <Dialog open={isEditDialogOpen} onOpenChange={setIsEditDialogOpen}>
        <DialogContent className="sm:max-w-[700px] max-h-[90vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle>{t('editTracking')}</DialogTitle>
          </DialogHeader>
          <form onSubmit={handleEditSubmit} className="space-y-6">
            {/* Basic Information (Read-only) */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">{t('basicInfo')}</h3>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div>
                  <Label>Student</Label>
                  <Input
                    value={selectedTracking?.studentName || ''}
                    disabled
                    className="bg-gray-100"
                  />
                </div>

                <div>
                  <Label>Date</Label>
                  <Input
                    type="date"
                    value={formData.trackingDate}
                    disabled
                    className="bg-gray-100"
                  />
                </div>

                <div>
                  <Label htmlFor="edit-attendance">Attendance Status *</Label>
                  <Select
                    value={formData.attendanceStatus}
                    onValueChange={(value) => setFormData({ ...formData, attendanceStatus: value as AttendanceStatus })}
                  >
                    <SelectTrigger id="edit-attendance">
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="Present">Present</SelectItem>
                      <SelectItem value="Absent">Absent</SelectItem>
                      <SelectItem value="Late">Late</SelectItem>
                      <SelectItem value="Excused">Excused</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              </div>
            </div>

            {/* Time Tracking */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">Time Tracking</h3>
              <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                <div>
                  <Label htmlFor="edit-checkin">Check In Time</Label>
                  <Input
                    id="edit-checkin"
                    type="time"
                    value={formData.checkInTime}
                    onChange={(e) => setFormData({ ...formData, checkInTime: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="edit-checkout">Check Out Time</Label>
                  <Input
                    id="edit-checkout"
                    type="time"
                    value={formData.checkOutTime}
                    onChange={(e) => setFormData({ ...formData, checkOutTime: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="edit-naptime">Nap Time</Label>
                  <Input
                    id="edit-naptime"
                    type="time"
                    value={formData.napTime}
                    onChange={(e) => setFormData({ ...formData, napTime: e.target.value })}
                  />
                </div>
              </div>
            </div>

            {/* Daily Care */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">Daily Care</h3>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div>
                  <Label htmlFor="edit-meals">Meals</Label>
                  <Input
                    id="edit-meals"
                    value={formData.meals}
                    onChange={(e) => setFormData({ ...formData, meals: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="edit-medicine">Medicine</Label>
                  <Input
                    id="edit-medicine"
                    value={formData.medicine}
                    onChange={(e) => setFormData({ ...formData, medicine: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="edit-activities">Activities</Label>
                  <Input
                    id="edit-activities"
                    value={formData.activities}
                    onChange={(e) => setFormData({ ...formData, activities: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="edit-toilet">Toilet Visits</Label>
                  <Input
                    id="edit-toilet"
                    value={formData.toiletVisits}
                    onChange={(e) => setFormData({ ...formData, toiletVisits: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="edit-water">Water Taken (cups)</Label>
                  <Input
                    id="edit-water"
                    type="number"
                    min="0"
                    value={formData.waterTakenCount}
                    onChange={(e) => setFormData({ ...formData, waterTakenCount: parseInt(e.target.value) || 0 })}
                  />
                </div>
              </div>
            </div>

            {/* Observations */}
            <div className="space-y-4">
              <h3 className="text-lg font-semibold">{t('observations')}</h3>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <div>
                  <Label htmlFor="edit-mood">{t('mood')}</Label>
                  <Input
                    id="edit-mood"
                    value={formData.mood}
                    onChange={(e) => setFormData({ ...formData, mood: e.target.value })}
                  />
                </div>

                <div>
                  <Label htmlFor="edit-behavior">{t('behavior')}</Label>
                  <Input
                    id="edit-behavior"
                    value={formData.behavior}
                    onChange={(e) => setFormData({ ...formData, behavior: e.target.value })}
                  />
                </div>

                <div className="sm:col-span-2">
                  <Label htmlFor="edit-notes">{t('notes')}</Label>
                  <textarea
                    id="edit-notes"
                    className="w-full px-3 py-2 border rounded-md min-h-[100px]"
                    value={formData.notes}
                    onChange={(e) => setFormData({ ...formData, notes: e.target.value })}
                  />
                </div>
              </div>
            </div>

            <DialogFooter>
              <Button type="button" variant="outline" onClick={() => setIsEditDialogOpen(false)}>
                {tCommon('cancel')}
              </Button>
              <Button type="submit">{tCommon('save')}</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={isDeleteDialogOpen} onOpenChange={setIsDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteTracking')}</AlertDialogTitle>
            <AlertDialogDescription>
              {selectedTracking && t('deleteConfirm', { 
                student: selectedTracking.studentName,
                date: new Date(selectedTracking.trackingDate).toLocaleDateString()
              })}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>{tCommon('cancel')}</AlertDialogCancel>
            <AlertDialogAction onClick={handleDelete} className="bg-red-600 hover:bg-red-700">
              {tCommon('delete')}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
