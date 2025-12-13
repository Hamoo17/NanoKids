'use client';

import { useEffect, useState, FormEvent } from 'react';
import { useRouter } from 'next/navigation';
import type { 
  StudentAttendanceDto, 
  CreateStudentAttendanceDto, 
  UpdateStudentAttendanceDto,
  StudentDto,
  ClassDto,
  LevelDto,
  BulkAttendanceDto,
  StudentAttendanceEntry
} from '@nanokids/api-client';
import { Plus, Search, Edit2, Trash2, Calendar, Users, CheckCircle } from 'lucide-react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { Checkbox } from '@/components/ui/checkbox';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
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

export default function StudentAttendancePage() {
  const router = useRouter();
  const { selectedBranches } = useBranchContext();
  const selectedBranchId = selectedBranches.includes('__all__') ? undefined : selectedBranches[0];
  const apiClient = useApiClient();

  const [attendances, setAttendances] = useState<StudentAttendanceDto[]>([]);
  const [students, setStudents] = useState<StudentDto[]>([]);
  const [classes, setClasses] = useState<ClassDto[]>([]);
  const [levels, setLevels] = useState<LevelDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [filterStudentId, setFilterStudentId] = useState<string>('');
  const [filterClassId, setFilterClassId] = useState<string>('');
  const [filterLevelId, setFilterLevelId] = useState<string>('');
  const [filterFromDate, setFilterFromDate] = useState<string>(new Date().toISOString().split('T')[0]);
  const [filterToDate, setFilterToDate] = useState<string>(new Date().toISOString().split('T')[0]);
  const [filterStatus, setFilterStatus] = useState<string>('');
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(25);
  const [totalCount, setTotalCount] = useState(0);

  // Bulk attendance state
  const [bulkAttendanceDate, setBulkAttendanceDate] = useState<string>(new Date().toISOString().split('T')[0]);
  const [bulkFilterClass, setBulkFilterClass] = useState<string>('');
  const [bulkFilterLevel, setBulkFilterLevel] = useState<string>('');
  const [bulkStudents, setBulkStudents] = useState<StudentDto[]>([]);
  const [bulkEntries, setBulkEntries] = useState<Map<string, StudentAttendanceEntry>>(new Map());
  const [isBulkDialogOpen, setIsBulkDialogOpen] = useState(false);

  // Individual attendance state
  const [isCreateDialogOpen, setIsCreateDialogOpen] = useState(false);
  const [isEditDialogOpen, setIsEditDialogOpen] = useState(false);
  const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false);
  const [selectedAttendance, setSelectedAttendance] = useState<StudentAttendanceDto | null>(null);

  const [formData, setFormData] = useState<CreateStudentAttendanceDto>({
    studentId: '',
    date: new Date().toISOString().split('T')[0],
    checkInTime: null,
    checkOutTime: null,
    attendanceStatus: 'Present' as AttendanceStatus,
    reason: null,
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

    loadData();
  }, [router, selectedBranchId, pageNumber, searchTerm, filterStudentId, filterClassId, filterLevelId, filterFromDate, filterToDate, filterStatus]);

  // Auto-reload bulk students when date or filters change in bulk dialog
  useEffect(() => {
    if (isBulkDialogOpen && bulkStudents.length > 0) {
      loadBulkStudents();
    }
  }, [bulkAttendanceDate, bulkFilterClass, bulkFilterLevel, isBulkDialogOpen]);

  const loadData = async () => {
    await Promise.all([
      loadStudents(),
      loadClasses(),
      loadLevels(),
      loadAttendances()
    ]);
  };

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
      }
    } catch (err: any) {
      console.error('Failed to load students:', err);
    }
  };

  const loadClasses = async () => {
    try {
      const result = await apiClient.classes.getClasses({
        pageNumber: 1,
        pageSize: 1000,
        branchId: selectedBranchId || undefined,
        isActive: true
      });

      if (result.success && result.data) {
        setClasses(result.data.items);
      }
    } catch (err: any) {
      console.error('Failed to load classes:', err);
    }
  };

  const loadLevels = async () => {
    try {
      const result = await apiClient.levels.getLevels({
        pageNumber: 1,
        pageSize: 1000,
        branchId: selectedBranchId || undefined
      });

      if (result.success && result.data) {
        setLevels(result.data.items);
      }
    } catch (err: any) {
      console.error('Failed to load levels:', err);
    }
  };

  const loadAttendances = async () => {
    try {
      setLoading(true);
      const result = await apiClient.studentAttendance.getStudentAttendances({
        pageNumber,
        pageSize,
        branchId: selectedBranchId || undefined,
        studentId: filterStudentId || undefined,
        classId: filterClassId || undefined,
        levelId: filterLevelId || undefined,
        fromDate: filterFromDate || undefined,
        toDate: filterToDate || undefined,
        status: filterStatus as AttendanceStatus | undefined,
        searchTerm: searchTerm || undefined
      });

      if (result.success && result.data) {
        setAttendances(result.data.items);
        setTotalCount(result.data.totalCount);
      } else {
        setError(result.error || 'Failed to load attendance records');
      }
    } catch (err: any) {
      setError(err.error || 'An unexpected error occurred');
    } finally {
      setLoading(false);
    }
  };

  // Bulk attendance functions
  const loadBulkStudents = async () => {
    try {
      const result = await apiClient.students.getStudents({
        pageNumber: 1,
        pageSize: 1000,
        branchId: selectedBranchId || undefined,
        classId: bulkFilterClass || undefined,
        levelId: bulkFilterLevel || undefined,
        isActive: true
      });

      if (result.success && result.data) {
        let filteredStudents = result.data.items;
        
        // Exclude students who already have an Absent record for this date
        try {
          const attendanceResult = await apiClient.studentAttendance.getStudentAttendances({
            pageNumber: 1,
            pageSize: 1000,
            branchId: selectedBranchId || undefined,
            fromDate: bulkAttendanceDate,
            toDate: bulkAttendanceDate,
            attendanceStatus: 'Absent'
          });

          if (attendanceResult.success && attendanceResult.data) {
            const absentStudentIds = new Set(
              attendanceResult.data.items.map(att => att.studentId)
            );
            
            // Filter out students who are already marked absent for this date
            filteredStudents = filteredStudents.filter(
              student => !absentStudentIds.has(student.id)
            );
          }
        } catch (err: any) {
          console.error('Failed to check absent students:', err);
          // Continue with all students if attendance check fails
        }

        setBulkStudents(filteredStudents);
        
        // Initialize entries with Present status for all students
        const newEntries = new Map<string, StudentAttendanceEntry>();
        filteredStudents.forEach(student => {
          newEntries.set(student.id, {
            studentId: student.id,
            attendanceStatus: 'Present',
            checkInTime: null,
            checkOutTime: null,
            reason: null
          });
        });
        setBulkEntries(newEntries);
      }
    } catch (err: any) {
      console.error('Failed to load students for bulk attendance:', err);
    }
  };

  const updateBulkEntry = (studentId: string, updates: Partial<StudentAttendanceEntry>) => {
    setBulkEntries(prev => {
      const newEntries = new Map(prev);
      const current = newEntries.get(studentId);
      if (current) {
        newEntries.set(studentId, { ...current, ...updates });
      }
      return newEntries;
    });
  };

  const handleBulkSubmit = async () => {
    setError('');

    // Filter entries to only include students marked as Absent
    const absentEntries = Array.from(bulkEntries.values()).filter(
      entry => entry.attendanceStatus === 'Absent'
    );

    if (absentEntries.length === 0) {
      setError('Please mark at least one student as Absent');
      return;
    }

    try {
      const dto: BulkAttendanceDto = {
        date: bulkAttendanceDate,
        branchId: selectedBranchId || '',
        classId: bulkFilterClass || null,
        levelId: bulkFilterLevel || null,
        entries: absentEntries
      };

      const result = await apiClient.studentAttendance.bulkCreateAttendance(dto);

      if (result.success) {
        setIsBulkDialogOpen(false);
        setBulkEntries(new Map());
        loadAttendances();
      } else {
        if (result.validationErrors) {
          setError(result.validationErrors.join('\n'));
        } else {
          setError(result.error || 'Failed to save attendance');
        }
      }
    } catch (err: any) {
      setError(err.error || 'An unexpected error occurred');
    }
  };

  // Individual attendance functions
  const validateForm = (): boolean => {
    const errors: Record<string, string> = {};

    if (!formData.studentId.trim()) {
      errors.studentId = 'Student is required';
    }

    if (!formData.date) {
      errors.date = 'Date is required';
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleCreateSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError('');

    if (!validateForm()) return;

    try {
      const result = await apiClient.studentAttendance.createStudentAttendance({
        ...formData,
        branchId: selectedBranchId || ''
      });

      if (result.success) {
        setIsCreateDialogOpen(false);
        resetForm();
        loadAttendances();
      } else {
        if (result.validationErrors) {
          setError(result.validationErrors.join('\n'));
        } else {
          setError(result.error || 'Failed to create attendance record');
        }
      }
    } catch (err: any) {
      setError(err.error || 'An unexpected error occurred');
    }
  };

  const handleEditSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError('');

    if (!selectedAttendance) return;

    try {
      const updateDto: UpdateStudentAttendanceDto = {
        checkInTime: formData.checkInTime,
        checkOutTime: formData.checkOutTime,
        attendanceStatus: formData.attendanceStatus,
        reason: formData.reason
      };

      const result = await apiClient.studentAttendance.updateStudentAttendance(
        selectedAttendance.id,
        updateDto
      );

      if (result.success) {
        setIsEditDialogOpen(false);
        setSelectedAttendance(null);
        resetForm();
        loadAttendances();
      } else {
        if (result.validationErrors) {
          setError(result.validationErrors.join('\n'));
        } else {
          setError(result.error || 'Failed to update attendance record');
        }
      }
    } catch (err: any) {
      setError(err.error || 'An unexpected error occurred');
    }
  };

  const handleDelete = async () => {
    if (!selectedAttendance) return;

    try {
      const result = await apiClient.studentAttendance.deleteStudentAttendance(selectedAttendance.id);

      if (result.success) {
        setIsDeleteDialogOpen(false);
        setSelectedAttendance(null);
        loadAttendances();
      } else {
        setError(result.error || 'Failed to delete attendance record');
      }
    } catch (err: any) {
      setError(err.error || 'An unexpected error occurred');
    }
  };

  const openBulkDialog = () => {
    setBulkAttendanceDate(new Date().toISOString().split('T')[0]);
    setBulkFilterClass('');
    setBulkFilterLevel('');
    setBulkEntries(new Map());
    setError('');
    setIsBulkDialogOpen(true);
  };

  const openCreateDialog = () => {
    resetForm();
    setIsCreateDialogOpen(true);
  };

  const openEditDialog = (attendance: StudentAttendanceDto) => {
    setSelectedAttendance(attendance);
    setFormData({
      studentId: attendance.studentId,
      date: attendance.date.split('T')[0],
      checkInTime: attendance.checkInTime,
      checkOutTime: attendance.checkOutTime,
      attendanceStatus: attendance.attendanceStatus as AttendanceStatus,
      reason: attendance.reason,
      branchId: attendance.branchId
    });
    setFormErrors({});
    setError('');
    setIsEditDialogOpen(true);
  };

  const openDeleteDialog = (attendance: StudentAttendanceDto) => {
    setSelectedAttendance(attendance);
    setError('');
    setIsDeleteDialogOpen(true);
  };

  const resetForm = () => {
    setFormData({
      studentId: '',
      date: new Date().toISOString().split('T')[0],
      checkInTime: null,
      checkOutTime: null,
      attendanceStatus: 'Present',
      reason: null,
      branchId: selectedBranchId || ''
    });
    setFormErrors({});
    setError('');
  };

  const getStatusBadge = (status: string) => {
    const variants: Record<string, 'default' | 'destructive' | 'secondary' | 'outline'> = {
      Present: 'default',
      Absent: 'destructive',
      Late: 'secondary',
      Excused: 'outline'
    };
    return <Badge variant={variants[status] || 'default'}>{status}</Badge>;
  };

  const totalPages = Math.ceil(totalCount / pageSize);

  if (loading && attendances.length === 0) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-green-600 mx-auto"></div>
          <p className="mt-4 text-gray-600">Loading attendance records...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="p-4 sm:p-6 lg:p-8">
      <div className="mb-6 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h2 className="text-3xl font-bold text-gray-900">Student Attendance</h2>
          <p className="text-gray-600 mt-1">Track daily student attendance</p>
        </div>
        <div className="flex gap-2">
          <Button onClick={openBulkDialog} className="bg-green-600 hover:bg-green-700">
            <CheckCircle className="mr-2 h-4 w-4" />
            Bulk Attendance
          </Button>
          <Button onClick={openCreateDialog} className="bg-green-600 hover:bg-green-700">
            <Plus className="mr-2 h-4 w-4" />
            Add Record
          </Button>
        </div>
      </div>

      {error && (
        <div className="rounded-md bg-red-50 p-4 mb-4">
          <p className="text-sm font-medium text-red-800">{error}</p>
        </div>
      )}

      <Card className="mb-6">
        <CardHeader>
          <CardTitle>Filters</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <div>
              <Label htmlFor="search">Search</Label>
              <div className="relative">
                <Search className="absolute left-3 top-3 h-4 w-4 text-gray-400" />
                <Input
                  id="search"
                  placeholder="Search by name..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="pl-10"
                />
              </div>
            </div>
            <div>
              <Label htmlFor="filterFromDate">From Date</Label>
              <Input
                id="filterFromDate"
                type="date"
                value={filterFromDate}
                onChange={(e) => setFilterFromDate(e.target.value)}
              />
            </div>
            <div>
              <Label htmlFor="filterToDate">To Date</Label>
              <Input
                id="filterToDate"
                type="date"
                value={filterToDate}
                onChange={(e) => setFilterToDate(e.target.value)}
              />
            </div>
            <div>
              <Label htmlFor="filterStudent">Student</Label>
              <Select 
                value={filterStudentId || '__all__'} 
                onValueChange={(val) => setFilterStudentId(val === '__all__' ? '' : val)}
              >
                <SelectTrigger id="filterStudent">
                  <SelectValue placeholder="All students" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="__all__">All students</SelectItem>
                  {students.map((student) => (
                    <SelectItem key={student.id} value={student.id}>
                      {student.firstName} {student.lastName}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div>
              <Label htmlFor="filterClass">Class</Label>
              <Select 
                value={filterClassId || '__all__'} 
                onValueChange={(val) => setFilterClassId(val === '__all__' ? '' : val)}
              >
                <SelectTrigger id="filterClass">
                  <SelectValue placeholder="All classes" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="__all__">All classes</SelectItem>
                  {classes.map((cls) => (
                    <SelectItem key={cls.id} value={cls.id}>
                      {cls.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div>
              <Label htmlFor="filterLevel">Level</Label>
              <Select 
                value={filterLevelId || '__all__'} 
                onValueChange={(val) => setFilterLevelId(val === '__all__' ? '' : val)}
              >
                <SelectTrigger id="filterLevel">
                  <SelectValue placeholder="All levels" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="__all__">All levels</SelectItem>
                  {levels.map((level) => (
                    <SelectItem key={level.id} value={level.id}>
                      {level.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
            <div>
              <Label htmlFor="filterStatus">Status</Label>
              <Select 
                value={filterStatus || '__all__'} 
                onValueChange={(val) => setFilterStatus(val === '__all__' ? '' : val)}
              >
                <SelectTrigger id="filterStatus">
                  <SelectValue placeholder="All statuses" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="__all__">All statuses</SelectItem>
                  <SelectItem value="Present">Present</SelectItem>
                  <SelectItem value="Absent">Absent</SelectItem>
                  <SelectItem value="Late">Late</SelectItem>
                  <SelectItem value="Excused">Excused</SelectItem>
                </SelectContent>
              </Select>
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Student</TableHead>
                  <TableHead>Class/Level</TableHead>
                  <TableHead>Date</TableHead>
                  <TableHead>Check In</TableHead>
                  <TableHead>Check Out</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead>Reason</TableHead>
                  <TableHead className="text-right">Actions</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {attendances.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={8} className="text-center py-8 text-gray-500">
                      No attendance records found
                    </TableCell>
                  </TableRow>
                ) : (
                  attendances.map((attendance) => (
                    <TableRow key={attendance.id}>
                      <TableCell className="font-medium">{attendance.studentName}</TableCell>
                      <TableCell>
                        <div className="text-sm">
                          {attendance.className && <div>{attendance.className}</div>}
                          {attendance.levelName && <div className="text-gray-500">{attendance.levelName}</div>}
                        </div>
                      </TableCell>
                      <TableCell>{new Date(attendance.date).toLocaleDateString()}</TableCell>
                      <TableCell>{attendance.checkInTime || '-'}</TableCell>
                      <TableCell>{attendance.checkOutTime || '-'}</TableCell>
                      <TableCell>{getStatusBadge(attendance.attendanceStatus)}</TableCell>
                      <TableCell className="max-w-xs truncate">{attendance.reason || '-'}</TableCell>
                      <TableCell className="text-right">
                        <div className="flex justify-end gap-2">
                          <Button
                            variant="ghost"
                            size="sm"
                            onClick={() => openEditDialog(attendance)}
                          >
                            <Edit2 className="h-4 w-4" />
                          </Button>
                          <Button
                            variant="ghost"
                            size="sm"
                            onClick={() => openDeleteDialog(attendance)}
                          >
                            <Trash2 className="h-4 w-4" />
                          </Button>
                        </div>
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </div>
        </CardContent>
      </Card>

      {totalPages > 1 && (
        <div className="mt-4 flex items-center justify-between">
          <p className="text-sm text-gray-700">
            Showing {(pageNumber - 1) * pageSize + 1} to {Math.min(pageNumber * pageSize, totalCount)} of {totalCount} records
          </p>
          <div className="flex gap-2">
            <Button
              variant="outline"
              onClick={() => setPageNumber(p => Math.max(1, p - 1))}
              disabled={pageNumber === 1}
            >
              Previous
            </Button>
            <Button
              variant="outline"
              onClick={() => setPageNumber(p => Math.min(totalPages, p + 1))}
              disabled={pageNumber === totalPages}
            >
              Next
            </Button>
          </div>
        </div>
      )}

      {/* Bulk Attendance Dialog */}
      <Dialog open={isBulkDialogOpen} onOpenChange={setIsBulkDialogOpen}>
        <DialogContent className="max-w-4xl max-h-[90vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle>Bulk Attendance</DialogTitle>
          </DialogHeader>
          <div className="space-y-4">
            {error && (
              <div className="rounded-md bg-red-50 p-3">
                <p className="text-sm text-red-800">{error}</p>
              </div>
            )}
            
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <Label htmlFor="bulkDate">Date</Label>
                <Input
                  id="bulkDate"
                  type="date"
                  value={bulkAttendanceDate}
                  onChange={(e) => setBulkAttendanceDate(e.target.value)}
                />
              </div>
              <div>
                <Label htmlFor="bulkClass">Filter by Class</Label>
                <Select value={bulkFilterClass || '__all__'} onValueChange={(val) => setBulkFilterClass(val === '__all__' ? '' : val)}>
                  <SelectTrigger id="bulkClass">
                    <SelectValue placeholder="All classes" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="__all__">All classes</SelectItem>
                    {classes.map((cls) => (
                      <SelectItem key={cls.id} value={cls.id}>
                        {cls.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
              <div>
                <Label htmlFor="bulkLevel">Filter by Level</Label>
                <Select value={bulkFilterLevel || '__all__'} onValueChange={(val) => setBulkFilterLevel(val === '__all__' ? '' : val)}>
                  <SelectTrigger id="bulkLevel">
                    <SelectValue placeholder="All levels" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="__all__">All levels</SelectItem>
                    {levels.map((level) => (
                      <SelectItem key={level.id} value={level.id}>
                        {level.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
            </div>

            <Button onClick={loadBulkStudents} className="w-full">
              <Users className="mr-2 h-4 w-4" />
              Load Students
            </Button>

            {bulkStudents.length > 0 && (
              <div className="border rounded-lg p-4 max-h-96 overflow-y-auto">
                <h4 className="font-semibold mb-3">Students ({bulkStudents.length})</h4>
                <div className="space-y-2">
                  {bulkStudents.map((student) => {
                    const entry = bulkEntries.get(student.id);
                    if (!entry) return null;

                    return (
                      <div key={student.id} className="flex items-center gap-4 p-3 border rounded hover:bg-gray-50">
                        <Checkbox
                          id={`absent-${student.id}`}
                          checked={entry.attendanceStatus === 'Absent'}
                          onCheckedChange={(checked) => {
                            updateBulkEntry(student.id, {
                              attendanceStatus: checked ? 'Absent' : 'Present',
                              reason: checked ? entry.reason : null
                            });
                          }}
                        />
                        <label htmlFor={`absent-${student.id}`} className="flex-1 cursor-pointer">
                          <p className="font-medium">{student.firstName} {student.lastName}</p>
                          <p className="text-sm text-gray-500">
                            {student.className} - {student.levelName}
                          </p>
                        </label>
                        {entry.attendanceStatus === 'Absent' && (
                          <Input
                            placeholder="Reason for absence..."
                            value={entry.reason || ''}
                            onChange={(e) => updateBulkEntry(student.id, { reason: e.target.value })}
                            className="w-64"
                          />
                        )}
                      </div>
                    );
                  })}
                </div>
              </div>
            )}
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setIsBulkDialogOpen(false)}>Cancel</Button>
            <Button 
              onClick={handleBulkSubmit} 
              disabled={Array.from(bulkEntries.values()).filter(e => e.attendanceStatus === 'Absent').length === 0}
            >
              Save Absent Students ({Array.from(bulkEntries.values()).filter(e => e.attendanceStatus === 'Absent').length})
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Create Dialog */}
      <Dialog open={isCreateDialogOpen} onOpenChange={setIsCreateDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Add Attendance Record</DialogTitle>
          </DialogHeader>
          <form onSubmit={handleCreateSubmit}>
            <div className="grid gap-4 py-4">
              {error && (
                <div className="rounded-md bg-red-50 p-3">
                  <p className="text-sm text-red-800">{error}</p>
                </div>
              )}
              
              <div className="grid gap-2">
                <Label htmlFor="create-student">Student *</Label>
                <Select
                  value={formData.studentId}
                  onValueChange={(val) => setFormData({...formData, studentId: val})}
                >
                  <SelectTrigger id="create-student">
                    <SelectValue placeholder="Select student" />
                  </SelectTrigger>
                  <SelectContent>
                    {students.map((student) => (
                      <SelectItem key={student.id} value={student.id}>
                        {student.firstName} {student.lastName}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
                {formErrors.studentId && <p className="text-sm text-red-600">{formErrors.studentId}</p>}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="create-date">Date *</Label>
                <Input
                  id="create-date"
                  type="date"
                  value={formData.date}
                  onChange={(e) => setFormData({...formData, date: e.target.value})}
                />
                {formErrors.date && <p className="text-sm text-red-600">{formErrors.date}</p>}
              </div>

              <div className="grid gap-2">
                <Label htmlFor="create-status">Status *</Label>
                <Select
                  value={formData.attendanceStatus}
                  onValueChange={(val) => setFormData({...formData, attendanceStatus: val as AttendanceStatus})}
                >
                  <SelectTrigger id="create-status">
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

              <div className="grid grid-cols-2 gap-4">
                <div className="grid gap-2">
                  <Label htmlFor="create-checkin">Check In</Label>
                  <Input
                    id="create-checkin"
                    type="time"
                    value={formData.checkInTime || ''}
                    onChange={(e) => setFormData({...formData, checkInTime: e.target.value || null})}
                  />
                </div>
                <div className="grid gap-2">
                  <Label htmlFor="create-checkout">Check Out</Label>
                  <Input
                    id="create-checkout"
                    type="time"
                    value={formData.checkOutTime || ''}
                    onChange={(e) => setFormData({...formData, checkOutTime: e.target.value || null})}
                  />
                </div>
              </div>

              <div className="grid gap-2">
                <Label htmlFor="create-reason">Reason</Label>
                <Input
                  id="create-reason"
                  placeholder="Optional reason for absence/lateness"
                  value={formData.reason || ''}
                  onChange={(e) => setFormData({...formData, reason: e.target.value || null})}
                />
              </div>
            </div>
            <DialogFooter>
              <Button type="button" variant="outline" onClick={() => setIsCreateDialogOpen(false)}>
                Cancel
              </Button>
              <Button type="submit">Create</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Edit Dialog */}
      <Dialog open={isEditDialogOpen} onOpenChange={setIsEditDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Edit Attendance Record</DialogTitle>
          </DialogHeader>
          <form onSubmit={handleEditSubmit}>
            <div className="grid gap-4 py-4">
              {error && (
                <div className="rounded-md bg-red-50 p-3">
                  <p className="text-sm text-red-800">{error}</p>
                </div>
              )}
              
              <div className="grid gap-2">
                <Label htmlFor="edit-status">Status *</Label>
                <Select
                  value={formData.attendanceStatus}
                  onValueChange={(val) => setFormData({...formData, attendanceStatus: val as AttendanceStatus})}
                >
                  <SelectTrigger id="edit-status">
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

              <div className="grid grid-cols-2 gap-4">
                <div className="grid gap-2">
                  <Label htmlFor="edit-checkin">Check In</Label>
                  <Input
                    id="edit-checkin"
                    type="time"
                    value={formData.checkInTime || ''}
                    onChange={(e) => setFormData({...formData, checkInTime: e.target.value || null})}
                  />
                </div>
                <div className="grid gap-2">
                  <Label htmlFor="edit-checkout">Check Out</Label>
                  <Input
                    id="edit-checkout"
                    type="time"
                    value={formData.checkOutTime || ''}
                    onChange={(e) => setFormData({...formData, checkOutTime: e.target.value || null})}
                  />
                </div>
              </div>

              <div className="grid gap-2">
                <Label htmlFor="edit-reason">Reason</Label>
                <Input
                  id="edit-reason"
                  placeholder="Optional reason for absence/lateness"
                  value={formData.reason || ''}
                  onChange={(e) => setFormData({...formData, reason: e.target.value || null})}
                />
              </div>
            </div>
            <DialogFooter>
              <Button type="button" variant="outline" onClick={() => setIsEditDialogOpen(false)}>
                Cancel
              </Button>
              <Button type="submit">Update</Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={isDeleteDialogOpen} onOpenChange={setIsDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Are you sure?</AlertDialogTitle>
            <AlertDialogDescription>
              This will delete the attendance record for {selectedAttendance?.studentName} on{' '}
              {selectedAttendance && new Date(selectedAttendance.date).toLocaleDateString()}.
              This action cannot be undone.
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Cancel</AlertDialogCancel>
            <AlertDialogAction onClick={handleDelete} className="bg-red-600 hover:bg-red-700">
              Delete
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
