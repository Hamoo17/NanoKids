'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useLocale, useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, User } from 'lucide-react';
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
import type { DriverDto, CreateDriverDto, UpdateDriverDto, BranchDto } from '@nanokids/api-client';

interface DriverFormData {
  driverName: string;
  phone: string;
  address: string;
  idNumber: string;
  branchId: string;
}

export default function DriversPage() {
  const t = useTranslations('drivers');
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
  const [drivers, setDrivers] = useState<DriverDto[]>([]);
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
  const [editingDriver, setEditingDriver] = useState<DriverDto | null>(null);
  const [formData, setFormData] = useState<DriverFormData>({
    driverName: '',
    phone: '',
    address: '',
    idNumber: '',
    branchId: '',
  });
  const [formErrors, setFormErrors] = useState<Partial<Record<keyof DriverFormData, string>>>({});
  const [submitting, setSubmitting] = useState(false);
  
  // Delete dialog state
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [driverToDelete, setDriverToDelete] = useState<DriverDto | null>(null);

  const loadDrivers = async () => {
    try {
      setLoading(true);
      const result = await apiClient.drivers.getDrivers({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
      });

      if (result.success && result.data) {
        setDrivers(result.data.items);
        setTotalCount(result.data.totalCount);
      } else {
        console.error('Failed to load drivers:', result.error);
      }
    } catch (error) {
      console.error('Failed to load drivers:', error);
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
    loadDrivers();
  }, [page, rowsPerPage, searchTerm, filterBranchId]);

  // Refresh data when branch selection changes
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadDrivers();
    }, 2000);

    return () => clearTimeout(timer);
  }, [selectedBranches]);
  // Refresh data when branch selection changes
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadBranches();
      loadDrivers();
    }, 2000);

    return () => clearTimeout(timer);
  }, [selectedBranches]);

  const handleChangePage = (newPage: number) => {
    setPage(newPage);
  };

  const handleChangeRowsPerPage = (newRowsPerPage: number) => {
    setRowsPerPage(newRowsPerPage);
    setPage(0);
  };

  const handleOpenDialog = (driver?: DriverDto) => {
    if (driver) {
      setEditingDriver(driver);
      setFormData({
        driverName: driver.driverName,
        phone: driver.phone || '',
        address: driver.address || '',
        idNumber: driver.idNumber || '',
        branchId: driver.branchId,
      });
    } else {
      // Create mode - auto-select single branch if only one selected
      const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
      const autoSelectedBranch = !isAllBranchesSelected && actualSelectedBranches.length === 1 
        ? actualSelectedBranches[0] 
        : '';
      
      setEditingDriver(null);
      setFormData({
        driverName: '',
        phone: '',
        address: '',
        idNumber: '',
        branchId: autoSelectedBranch,
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingDriver(null);
    setFormErrors({});
  };

  const validateForm = (): boolean => {
    const errors: Partial<Record<keyof DriverFormData, string>> = {};

    if (!formData.driverName.trim()) {
      errors.driverName = t('nameRequired');
    } else if (formData.driverName.length > 128) {
      errors.driverName = t('nameMaxLength');
    }

    if (formData.phone && formData.phone.length > 20) {
      errors.phone = t('phoneMaxLength');
    }

    if (formData.address && formData.address.length > 256) {
      errors.address = t('addressMaxLength');
    }

    if (formData.idNumber && formData.idNumber.length > 50) {
      errors.idNumber = t('idNumberMaxLength');
    }

    if (!editingDriver && !formData.branchId) {
      errors.branchId = t('branchRequired');
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    try {
      setSubmitting(true);

      if (editingDriver) {
        const updateData: UpdateDriverDto = {
          driverName: formData.driverName,
          phone: formData.phone || undefined,
          address: formData.address || undefined,
          idNumber: formData.idNumber || undefined,
        };

        const result = await apiClient.drivers.updateDriver(editingDriver.id, updateData);
        
        if (result.success) {
          await loadDrivers();
          handleCloseDialog();
          toast.success(t('updateSuccess'));
        } else {
          toast.error(result.error || t('updateError'));
        }
      } else {
        const createData: CreateDriverDto = {
          driverName: formData.driverName,
          phone: formData.phone || undefined,
          address: formData.address || undefined,
          idNumber: formData.idNumber || undefined,
          branchId: formData.branchId,
        };

        const result = await apiClient.drivers.createDriver(createData);
        
        if (result.success) {
          await loadDrivers();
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
      console.error('Failed to save driver:', error);
      toast.error(error?.error || t(editingDriver ? 'updateError' : 'createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (driver: DriverDto) => {
    if (driver.assignedBusesCount > 0) {
      toast.error(t('deleteErrorBuses'));
      return;
    }

    setDriverToDelete(driver);
    setDeleteDialogOpen(true);
  };

  const confirmDelete = async () => {
    if (!driverToDelete) return;

    try {
      const result = await apiClient.drivers.deleteDriver(driverToDelete.id);
      
      if (result.success) {
        await loadDrivers();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete driver:', error);
      toast.error(error?.error || t('deleteError'));
    } finally {
      setDeleteDialogOpen(false);
      setDriverToDelete(null);
    }
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <User className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addDriver')}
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
                  onChange={(value) => setFilterBranchId(value)}
                  allowAll={true}
                  placeholder="All Branches"
                  filterBySelected={true}
                />
              </div>
            )}

            {/* Refresh Button */}
            <div className="flex justify-end">
              <Button variant="outline" size="icon" onClick={loadDrivers} disabled={loading}>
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
                <TableHead className={getTableHeadClass()}>{t('driverName')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('phone')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('idNumber')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('assignedBuses')}</TableHead>
                {hasMultipleBranches && <TableHead className={getTableHeadClass()}>{t('branch')}</TableHead>}
                <TableHead className={getTableHeadClass('text-right')}>{tCommon('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 6 : 5} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : drivers.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 6 : 5} className="text-center py-8 text-gray-500">
                    {t('noDrivers')}
                  </TableCell>
                </TableRow>
              ) : (
                drivers.map((driver) => (
                  <TableRow key={driver.id}>
                    <TableCell>
                      <div>
                        <p className="font-medium">{driver.driverName}</p>
                        {driver.address && (
                          <p className="text-sm text-gray-500">{driver.address}</p>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>
                      {driver.phone || <span className="text-gray-400">-</span>}
                    </TableCell>
                    <TableCell>
                      {driver.idNumber || <span className="text-gray-400">-</span>}
                    </TableCell>
                    <TableCell>
                      <Badge variant={driver.assignedBusesCount > 0 ? 'default' : 'secondary'}>
                        {t('assignedBusesCount', { count: driver.assignedBusesCount })}
                      </Badge>
                    </TableCell>
                    {hasMultipleBranches && <TableCell>{driver.branchName}</TableCell>}
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleOpenDialog(driver)}
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleDeleteClick(driver)}
                          disabled={driver.assignedBusesCount > 0}
                        >
                          <Trash2 className={`h-4 w-4 ${driver.assignedBusesCount > 0 ? 'text-gray-400' : 'text-red-600'}`} />
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                ))
              )}
            </TableBody>
          </Table>
          
          {/* Pagination */}
          {!loading && drivers.length > 0 && (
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
              {editingDriver ? t('editDriver') : t('createNewDriver')}
            </DialogTitle>
          </DialogHeader>
          
          <div className="grid gap-4 py-4">
            {/* Driver Name Field */}
            <div className="grid gap-2">
              <Label htmlFor="driverName">{t('driverName')} *</Label>
              <Input
                id="driverName"
                value={formData.driverName}
                onChange={(e) => setFormData({ ...formData, driverName: e.target.value })}
                className={formErrors.driverName ? 'border-red-500' : ''}
              />
              {formErrors.driverName && (
                <p className="text-sm text-red-500">{formErrors.driverName}</p>
              )}
            </div>

            {/* Phone Field */}
            <div className="grid gap-2">
              <Label htmlFor="phone">{t('phone')} ({t('optional')})</Label>
              <Input
                id="phone"
                type="tel"
                value={formData.phone}
                onChange={(e) => setFormData({ ...formData, phone: e.target.value })}
                className={formErrors.phone ? 'border-red-500' : ''}
              />
              {formErrors.phone && (
                <p className="text-sm text-red-500">{formErrors.phone}</p>
              )}
            </div>

            {/* ID Number Field */}
            <div className="grid gap-2">
              <Label htmlFor="idNumber">{t('idNumber')} ({t('optional')})</Label>
              <Input
                id="idNumber"
                value={formData.idNumber}
                onChange={(e) => setFormData({ ...formData, idNumber: e.target.value })}
                className={formErrors.idNumber ? 'border-red-500' : ''}
              />
              {formErrors.idNumber && (
                <p className="text-sm text-red-500">{formErrors.idNumber}</p>
              )}
            </div>

            {/* Address Field */}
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

            {/* Branch Field (only for create) */}
            {!editingDriver && (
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
              {submitting ? t('saving') : (editingDriver ? tCommon('save') : tCommon('create'))}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteDriver')}</AlertDialogTitle>
            <AlertDialogDescription>
              {driverToDelete && t('deleteConfirm', { name: driverToDelete.driverName })}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>{tCommon('cancel')}</AlertDialogCancel>
            <AlertDialogAction onClick={confirmDelete} className="bg-red-600 hover:bg-red-700">
              {t('delete')}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
