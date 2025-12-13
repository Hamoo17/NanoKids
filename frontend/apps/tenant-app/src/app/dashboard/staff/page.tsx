'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { Plus, Search, RefreshCw, Pencil, Trash2, Users } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { Checkbox } from '@/components/ui/checkbox';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { useApiClient } from '@/lib/api-client';
import { BranchSelector } from '@/components/BranchSelector';
import { RoleSelector } from '@/components/RoleSelector';
import { useBranchContext } from '@/contexts/BranchContext';
import type { StaffDto, CreateStaffDto, UpdateStaffDto } from '@nanokids/api-client';

interface FormData {
  firstName: string;
  lastName: string;
  phone: string;
  hireDate: string;
  baseSalary: number;
  deviceUserID: string;
  isActive: boolean;
  workStartTime: string;
  workEndTime: string;
  gracePeriod: number;
  show_salary: boolean;
  show_attend: boolean;
  show_Leave: boolean;
  work_days: number;
  roleID: string;
  userId: string;
  branchId: string;
}

interface FormErrors {
  [key: string]: string;
}

export default function StaffPage() {
  const router = useRouter();
  const { isAllBranchesSelected, selectedBranches, hasMultipleBranches } = useBranchContext();
  const apiClient = useApiClient();

  const [staff, setStaff] = useState<StaffDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [searchTerm, setSearchTerm] = useState('');
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');
  const [filterRoleId, setFilterRoleId] = useState<string>('__all__');
  const [filterActive, setFilterActive] = useState<string>('');

  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingStaff, setEditingStaff] = useState<StaffDto | null>(null);
  const [formData, setFormData] = useState<FormData>({
    firstName: '',
    lastName: '',
    phone: '',
    hireDate: new Date().toISOString().split('T')[0],
    baseSalary: 0,
    deviceUserID: '',
    isActive: true,
    workStartTime: '08:00',
    workEndTime: '17:00',
    gracePeriod: 15,
    show_salary: true,
    show_attend: true,
    show_Leave: true,
    work_days: 31,
    roleID: '',
    userId: '',
    branchId: '',
  });
  const [formErrors, setFormErrors] = useState<FormErrors>({});
  const [submitting, setSubmitting] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [staffToDelete, setStaffToDelete] = useState<StaffDto | null>(null);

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
      loadStaff();
    }, 2000);
    return () => clearTimeout(timer);
  }, [selectedBranches]);

  const loadStaff = async () => {
    try {
      setLoading(true);
      const result = await apiClient.staff.getStaff({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
        roleID: (filterRoleId && filterRoleId !== '__all__') ? filterRoleId : undefined,
        isActive: filterActive === '' ? undefined : filterActive === 'true',
      });

      if (result.success && result.data) {
        setStaff(result.data.items);
        setTotalCount(result.data.totalCount);
      }
    } catch (error) {
      console.error('Failed to load staff:', error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadStaff();
  }, [page, rowsPerPage, searchTerm, filterBranchId, filterRoleId, filterActive]);

  const handleOpenDialog = (member?: StaffDto) => {
    if (member) {
      setEditingStaff(member);
      setFormData({
        firstName: member.firstName,
        lastName: member.lastName,
        phone: member.phone || '',
        hireDate: member.hireDate ? member.hireDate.split('T')[0] : new Date().toISOString().split('T')[0],
        baseSalary: member.baseSalary,
        deviceUserID: member.deviceUserID || '',
        isActive: member.isActive,
        workStartTime: member.workStartTime || '08:00',
        workEndTime: member.workEndTime || '17:00',
        gracePeriod: member.gracePeriod,
        show_salary: member.show_salary,
        show_attend: member.show_attend,
        show_Leave: member.show_Leave,
        work_days: member.work_days,
        roleID: member.roleID || '',
        userId: member.userId || '',
        branchId: member.branchId,
      });
    } else {
      setEditingStaff(null);
      setFormData({
        firstName: '',
        lastName: '',
        phone: '',
        hireDate: new Date().toISOString().split('T')[0],
        baseSalary: 0,
        deviceUserID: '',
        isActive: true,
        workStartTime: '08:00',
        workEndTime: '17:00',
        gracePeriod: 15,
        show_salary: true,
        show_attend: true,
        show_Leave: true,
        work_days: 31,
        roleID: '',
        userId: '',
        branchId: '',
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingStaff(null);
    setFormErrors({});
  };

  const validateForm = (): boolean => {
    const errors: FormErrors = {};

    if (!formData.firstName.trim()) {
      errors.firstName = 'First name is required';
    }

    if (!formData.lastName.trim()) {
      errors.lastName = 'Last name is required';
    }

    if (formData.baseSalary < 0) {
      errors.baseSalary = 'Salary must be >= 0';
    }

    if (!editingStaff && !formData.branchId) {
      errors.branchId = 'Branch is required';
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    try {
      setSubmitting(true);

      if (editingStaff) {
        const updateData: UpdateStaffDto = {
          firstName: formData.firstName,
          lastName: formData.lastName,
          phone: formData.phone || undefined,
          hireDate: formData.hireDate || undefined,
          baseSalary: formData.baseSalary,
          deviceUserID: formData.deviceUserID || undefined,
          isActive: formData.isActive,
          workStartTime: formData.workStartTime || undefined,
          workEndTime: formData.workEndTime || undefined,
          gracePeriod: formData.gracePeriod,
          show_salary: formData.show_salary,
          show_attend: formData.show_attend,
          show_Leave: formData.show_Leave,
          work_days: formData.work_days,
          roleID: formData.roleID || undefined,
        };

        const result = await apiClient.staff.updateStaff(editingStaff.id, updateData);

        if (result.success) {
          await loadStaff();
          handleCloseDialog();
          toast.success('Staff updated successfully');
        } else {
          toast.error(result.error || 'Failed to update staff');
        }
      } else {
        const createData: CreateStaffDto = {
          firstName: formData.firstName,
          lastName: formData.lastName,
          phone: formData.phone || undefined,
          hireDate: formData.hireDate || undefined,
          baseSalary: formData.baseSalary,
          deviceUserID: formData.deviceUserID || undefined,
          isActive: formData.isActive,
          workStartTime: formData.workStartTime || undefined,
          workEndTime: formData.workEndTime || undefined,
          gracePeriod: formData.gracePeriod,
          show_salary: formData.show_salary,
          show_attend: formData.show_attend,
          show_Leave: formData.show_Leave,
          work_days: formData.work_days,
          roleID: formData.roleID || undefined,
          branchId: formData.branchId,
        };

        const result = await apiClient.staff.createStaff(createData);

        if (result.success) {
          await loadStaff();
          handleCloseDialog();
          toast.success('Staff created successfully');
        } else {
          toast.error(result.error || 'Failed to create staff');
        }
      }
    } catch (error: any) {
      console.error('Failed to save staff:', error);
      toast.error(error?.error || 'An error occurred');
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (member: StaffDto) => {
    setStaffToDelete(member);
    setDeleteDialogOpen(true);
  };

  const confirmDelete = async () => {
    if (!staffToDelete) return;

    try {
      const result = await apiClient.staff.deleteStaff(staffToDelete.id);

      if (result.success) {
        await loadStaff();
        toast.success('Staff deleted successfully');
      } else {
        toast.error(result.error || 'Failed to delete staff');
      }
    } catch (error: any) {
      console.error('Failed to delete staff:', error);
      toast.error(error?.error || 'An error occurred');
    } finally {
      setDeleteDialogOpen(false);
      setStaffToDelete(null);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Users className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">Staff</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          Add Staff
        </Button>
      </div>

      <Card>
        <CardContent className="pt-6">
          <div className="grid grid-cols-1 md:grid-cols-5 gap-4">
            <div className="md:col-span-2">
              <div className="relative">
                <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-gray-400" />
                <Input
                  placeholder="Search staff..."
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
                  placeholder="All Branches"
                />
              </div>
            )}

            <div>
              <RoleSelector
                value={filterRoleId}
                onChange={(value) => setFilterRoleId(value)}
                placeholder="All Roles"
              />
            </div>

            <div className="flex justify-end">
              <Button variant="outline" size="icon" onClick={loadStaff} disabled={loading}>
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
                <TableHead>Full Name</TableHead>
                <TableHead>Phone</TableHead>
                <TableHead>Role</TableHead>
                {hasMultipleBranches && <TableHead>Branch</TableHead>}
                <TableHead>Salary</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 7 : 6} className="text-center py-8">
                    Loading...
                  </TableCell>
                </TableRow>
              ) : staff.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 7 : 6} className="text-center py-8 text-gray-500">
                    No staff found
                  </TableCell>
                </TableRow>
              ) : (
                staff.map((member) => (
                  <TableRow key={member.id}>
                    <TableCell className="font-medium">{member.fullName}</TableCell>
                    <TableCell>{member.phone || '-'}</TableCell>
                    <TableCell>{member.roleName || '-'}</TableCell>
                    {hasMultipleBranches && <TableCell>{member.branchName}</TableCell>}
                    <TableCell>${member.baseSalary}</TableCell>
                    <TableCell>
                      <Badge variant={member.isActive ? 'default' : 'secondary'}>
                        {member.isActive ? 'Active' : 'Inactive'}
                      </Badge>
                    </TableCell>
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button variant="ghost" size="sm" onClick={() => handleOpenDialog(member)}>
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button variant="ghost" size="sm" onClick={() => handleDeleteClick(member)}>
                          <Trash2 className="h-4 w-4 text-red-600" />
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                ))
              )}
            </TableBody>
          </Table>

          {!loading && staff.length > 0 && (
            <div className="flex items-center justify-between px-6 py-4 border-t">
              <div className="text-sm text-gray-500">
                Showing {page * rowsPerPage + 1} to {Math.min((page + 1) * rowsPerPage, totalCount)} of {totalCount} results
              </div>
              <div className="flex items-center gap-2">
                <Select value={String(rowsPerPage)} onValueChange={(value) => { setRowsPerPage(parseInt(value)); setPage(0); }}>
                  <SelectTrigger className="w-[120px]">
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="5">5 per page</SelectItem>
                    <SelectItem value="10">10 per page</SelectItem>
                    <SelectItem value="25">25 per page</SelectItem>
                    <SelectItem value="50">50 per page</SelectItem>
                  </SelectContent>
                </Select>
                <div className="flex gap-1">
                  <Button variant="outline" size="sm" onClick={() => setPage(0)} disabled={page === 0}>First</Button>
                  <Button variant="outline" size="sm" onClick={() => setPage(page - 1)} disabled={page === 0}>Previous</Button>
                  <Button variant="outline" size="sm" onClick={() => setPage(page + 1)} disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>Next</Button>
                  <Button variant="outline" size="sm" onClick={() => setPage(Math.ceil(totalCount / rowsPerPage) - 1)} disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>Last</Button>
                </div>
              </div>
            </div>
          )}
        </CardContent>
      </Card>

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent className="sm:max-w-[700px] max-h-[90vh] overflow-y-auto">
          <DialogHeader>
            <DialogTitle>{editingStaff ? 'Edit Staff' : 'Create New Staff'}</DialogTitle>
          </DialogHeader>

          <div className="grid gap-4 py-4">
            {/* Basic Information */}
            <div className="space-y-2">
              <h3 className="text-sm font-semibold text-gray-700">Basic Information</h3>
              <div className="grid grid-cols-2 gap-4">
                <div className="grid gap-2">
                  <Label htmlFor="firstName">First Name *</Label>
                  <Input
                    id="firstName"
                    value={formData.firstName}
                    onChange={(e) => setFormData({ ...formData, firstName: e.target.value })}
                    className={formErrors.firstName ? 'border-red-500' : ''}
                  />
                  {formErrors.firstName && <p className="text-sm text-red-500">{formErrors.firstName}</p>}
                </div>

                <div className="grid gap-2">
                  <Label htmlFor="lastName">Last Name *</Label>
                  <Input
                    id="lastName"
                    value={formData.lastName}
                    onChange={(e) => setFormData({ ...formData, lastName: e.target.value })}
                    className={formErrors.lastName ? 'border-red-500' : ''}
                  />
                  {formErrors.lastName && <p className="text-sm text-red-500">{formErrors.lastName}</p>}
                </div>
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div className="grid gap-2">
                  <Label htmlFor="phone">Phone</Label>
                  <Input
                    id="phone"
                    value={formData.phone}
                    onChange={(e) => setFormData({ ...formData, phone: e.target.value })}
                  />
                </div>

                <div className="grid gap-2">
                  <Label htmlFor="hireDate">Hire Date</Label>
                  <Input
                    id="hireDate"
                    type="date"
                    value={formData.hireDate}
                    onChange={(e) => setFormData({ ...formData, hireDate: e.target.value })}
                  />
                </div>
              </div>
            </div>

            {/* Employment Details */}
            <div className="space-y-2 border-t pt-4">
              <h3 className="text-sm font-semibold text-gray-700">Employment Details</h3>
              <div className="grid grid-cols-2 gap-4">
                <div className="grid gap-2">
                  <Label htmlFor="baseSalary">Base Salary *</Label>
                  <Input
                    id="baseSalary"
                    type="number"
                    min={0}
                    step={0.01}
                    value={formData.baseSalary}
                    onChange={(e) => setFormData({ ...formData, baseSalary: parseFloat(e.target.value) || 0 })}
                    className={formErrors.baseSalary ? 'border-red-500' : ''}
                  />
                  {formErrors.baseSalary && <p className="text-sm text-red-500">{formErrors.baseSalary}</p>}
                </div>

                <div className="grid gap-2">
                  <Label htmlFor="roleID">Role</Label>
                  <RoleSelector
                    value={formData.roleID}
                    onChange={(value) => setFormData({ ...formData, roleID: value })}
                  />
                </div>
              </div>

              {!editingStaff && (
                <div className="grid gap-2">
                  <Label htmlFor="branchId">Branch *</Label>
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

            {/* Work Schedule */}
            <div className="space-y-2 border-t pt-4">
              <h3 className="text-sm font-semibold text-gray-700">Work Schedule</h3>
              <div className="grid grid-cols-3 gap-4">
                <div className="grid gap-2">
                  <Label htmlFor="workStartTime">Start Time</Label>
                  <Input
                    id="workStartTime"
                    type="time"
                    value={formData.workStartTime}
                    onChange={(e) => setFormData({ ...formData, workStartTime: e.target.value })}
                  />
                </div>

                <div className="grid gap-2">
                  <Label htmlFor="workEndTime">End Time</Label>
                  <Input
                    id="workEndTime"
                    type="time"
                    value={formData.workEndTime}
                    onChange={(e) => setFormData({ ...formData, workEndTime: e.target.value })}
                  />
                </div>

                <div className="grid gap-2">
                  <Label htmlFor="gracePeriod">Grace Period (min)</Label>
                  <Input
                    id="gracePeriod"
                    type="number"
                    min={0}
                    max={60}
                    value={formData.gracePeriod}
                    onChange={(e) => setFormData({ ...formData, gracePeriod: parseInt(e.target.value) || 0 })}
                  />
                </div>
              </div>

              <div className="grid gap-2">
                <Label htmlFor="work_days">Work Days (per month)</Label>
                <Input
                  id="work_days"
                  type="number"
                  min={1}
                  max={31}
                  value={formData.work_days}
                  onChange={(e) => setFormData({ ...formData, work_days: parseInt(e.target.value) || 0 })}
                />
              </div>
            </div>

            {/* System & Permissions */}
            <div className="space-y-2 border-t pt-4">
              <h3 className="text-sm font-semibold text-gray-700">System & Permissions</h3>
              <div className="grid grid-cols-2 gap-4">
                <div className="grid gap-2">
                  <Label htmlFor="deviceUserID">Device User ID</Label>
                  <Input
                    id="deviceUserID"
                    value={formData.deviceUserID}
                    onChange={(e) => setFormData({ ...formData, deviceUserID: e.target.value })}
                    placeholder="Optional"
                  />
                </div>

                <div className="grid gap-2">
                  <Label htmlFor="userId">User ID</Label>
                  <Input
                    id="userId"
                    value={formData.userId}
                    onChange={(e) => setFormData({ ...formData, userId: e.target.value })}
                    placeholder="Optional"
                    disabled={!!editingStaff}
                  />
                </div>
              </div>

              <div className="space-y-3 pt-2">
                <div className="flex items-center space-x-2">
                  <Checkbox
                    id="show_salary"
                    checked={formData.show_salary}
                    onCheckedChange={(checked) => setFormData({ ...formData, show_salary: checked as boolean })}
                  />
                  <Label htmlFor="show_salary" className="font-normal cursor-pointer">
                    Show Salary Information
                  </Label>
                </div>

                <div className="flex items-center space-x-2">
                  <Checkbox
                    id="show_attend"
                    checked={formData.show_attend}
                    onCheckedChange={(checked) => setFormData({ ...formData, show_attend: checked as boolean })}
                  />
                  <Label htmlFor="show_attend" className="font-normal cursor-pointer">
                    Show Attendance Information
                  </Label>
                </div>

                <div className="flex items-center space-x-2">
                  <Checkbox
                    id="show_Leave"
                    checked={formData.show_Leave}
                    onCheckedChange={(checked) => setFormData({ ...formData, show_Leave: checked as boolean })}
                  />
                  <Label htmlFor="show_Leave" className="font-normal cursor-pointer">
                    Show Leave Information
                  </Label>
                </div>

                <div className="flex items-center space-x-2">
                  <Checkbox
                    id="isActive"
                    checked={formData.isActive}
                    onCheckedChange={(checked) => setFormData({ ...formData, isActive: checked as boolean })}
                  />
                  <Label htmlFor="isActive" className="font-normal cursor-pointer">
                    Active Status
                  </Label>
                </div>
              </div>
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={handleCloseDialog} disabled={submitting}>Cancel</Button>
            <Button onClick={handleSubmit} disabled={submitting}>
              {submitting ? 'Saving...' : (editingStaff ? 'Save' : 'Create')}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>Delete Staff Member</AlertDialogTitle>
            <AlertDialogDescription>
              {staffToDelete && (
                <>
                  Are you sure you want to delete <span className="font-semibold">{staffToDelete.fullName}</span>?
                  <br />
                  This action cannot be undone.
                </>
              )}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Cancel</AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmDelete}
              className="bg-red-600 hover:bg-red-700"
            >
              Delete
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
