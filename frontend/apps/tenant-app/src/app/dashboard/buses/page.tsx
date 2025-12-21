'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useLocale, useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, Bus as BusIcon } from 'lucide-react';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { useApiClient } from '@/lib/api-client';
import { useBranchContext } from '@/contexts/BranchContext';
import { BranchSelector } from '@/components/BranchSelector';
import type { BusDto, CreateBusDto, UpdateBusDto, DriverDto, BranchDto } from '@nanokids/api-client';

interface BusFormData {
  busName: string;
  branchId: string;
  driverId: string;
}

export default function BusesPage() {
  const t = useTranslations('buses');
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
  const [buses, setBuses] = useState<BusDto[]>([]);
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
  const [editingBus, setEditingBus] = useState<BusDto | null>(null);
  const [formData, setFormData] = useState<BusFormData>({
    busName: '',
    branchId: '',
    driverId: '',
  });
  const [formErrors, setFormErrors] = useState<Partial<Record<keyof BusFormData, string>>>({});
  const [submitting, setSubmitting] = useState(false);
  
  // Delete dialog state
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [busToDelete, setBusToDelete] = useState<BusDto | null>(null);

  const loadBuses = async () => {
    try {
      setLoading(true);
      const result = await apiClient.buses.getBuses({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
      });

      if (result.success && result.data) {
        setBuses(result.data.items);
        setTotalCount(result.data.totalCount);
      } else {
        console.error('Failed to load buses:', result.error);
      }
    } catch (error) {
      console.error('Failed to load buses:', error);
    } finally {
      setLoading(false);
    }
  };

  const loadDrivers = async () => {
    try {
      const result = await apiClient.drivers.getDrivers({
        pageSize: 1000, // Get all drivers for selection
      });

      if (result.success && result.data) {
        setDrivers(result.data.items);
      }
    } catch (error) {
      console.error('Failed to load drivers:', error);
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
    loadDrivers();
    // Sync filter with context on mount
    if (isAllBranchesSelected || selectedBranches.length > 1) {
      setFilterBranchId('__all__');
    } else if (selectedBranches.length === 1) {
      setFilterBranchId(selectedBranches[0]);
    }
  }, []);

  useEffect(() => {
    loadBuses();
  }, [page, rowsPerPage, searchTerm, filterBranchId]);

  // Refresh data when branch selection changes
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadBranches();
      loadBuses();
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

  const handleOpenDialog = (bus?: BusDto) => {
    if (bus) {
      setEditingBus(bus);
      setFormData({
        busName: bus.busName,
        branchId: bus.branchId,
        driverId: bus.driverId || '',
      });
    } else {
      // Create mode - auto-select single branch if only one selected
      const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
      const autoSelectedBranch = !isAllBranchesSelected && actualSelectedBranches.length === 1 
        ? actualSelectedBranches[0] 
        : '';
      
      setEditingBus(null);
      setFormData({
        busName: '',
        branchId: autoSelectedBranch,
        driverId: '',
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingBus(null);
    setFormErrors({});
  };

  const validateForm = (): boolean => {
    const errors: Partial<Record<keyof BusFormData, string>> = {};

    if (!formData.busName.trim()) {
      errors.busName = t('nameRequired');
    } else if (formData.busName.length > 128) {
      errors.busName = t('nameMaxLength');
    }

    if (!editingBus && !formData.branchId) {
      errors.branchId = t('branchRequired');
    }

    setFormErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async () => {
    if (!validateForm()) return;

    try {
      setSubmitting(true);

      if (editingBus) {
        const updateData: UpdateBusDto = {
          busName: formData.busName,
          driverId: formData.driverId || undefined,
        };

        const result = await apiClient.buses.updateBus(editingBus.id, updateData);
        
        if (result.success) {
          await loadBuses();
          handleCloseDialog();
          toast.success(t('updateSuccess'));
        } else {
          toast.error(result.error || t('updateError'));
        }
      } else {
        const createData: CreateBusDto = {
          busName: formData.busName,
          branchId: formData.branchId,
          driverId: formData.driverId || undefined,
        };

        const result = await apiClient.buses.createBus(createData);
        
        if (result.success) {
          await loadBuses();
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
      console.error('Failed to save bus:', error);
      toast.error(error?.error || t(editingBus ? 'updateError' : 'createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDeleteClick = (bus: BusDto) => {
    setBusToDelete(bus);
    setDeleteDialogOpen(true);
  };

  const confirmDelete = async () => {
    if (!busToDelete) return;

    try {
      const result = await apiClient.buses.deleteBus(busToDelete.id);
      
      if (result.success) {
        await loadBuses();
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete bus:', error);
      toast.error(error?.error || t('deleteError'));
    } finally {
      setDeleteDialogOpen(false);
      setBusToDelete(null);
    }
  };

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <BusIcon className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addBus')}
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
              <Button variant="outline" size="icon" onClick={loadBuses} disabled={loading}>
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
                <TableHead className={getTableHeadClass()}>{t('busName')}</TableHead>
                <TableHead className={getTableHeadClass()}>{t('driver')}</TableHead>
                {hasMultipleBranches && <TableHead className={getTableHeadClass()}>{t('branch')}</TableHead>}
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
              ) : buses.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 4 : 3} className="text-center py-8 text-gray-500">
                    {t('noBuses')}
                  </TableCell>
                </TableRow>
              ) : (
                buses.map((bus) => (
                  <TableRow key={bus.id}>
                    <TableCell>
                      <p className="font-medium">{bus.busName}</p>
                    </TableCell>
                    <TableCell>
                      {bus.driverName || <span className="text-gray-400">{t('noDriver')}</span>}
                    </TableCell>
                    {hasMultipleBranches && <TableCell>{bus.branchName}</TableCell>}
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleOpenDialog(bus)}
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleDeleteClick(bus)}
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
          {!loading && buses.length > 0 && (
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
              {editingBus ? t('editBus') : t('createNewBus')}
            </DialogTitle>
          </DialogHeader>
          
          <div className="grid gap-4 py-4">
            {/* Bus Name Field */}
            <div className="grid gap-2">
              <Label htmlFor="busName">{t('busName')} *</Label>
              <Input
                id="busName"
                value={formData.busName}
                onChange={(e) => setFormData({ ...formData, busName: e.target.value })}
                className={formErrors.busName ? 'border-red-500' : ''}
              />
              {formErrors.busName && (
                <p className="text-sm text-red-500">{formErrors.busName}</p>
              )}
            </div>

            {/* Branch Field (only for create) */}
            {!editingBus && (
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

            {/* Driver Field */}
            <div className="grid gap-2">
              <Label htmlFor="driverId">{t('driver')} ({t('optional')})</Label>
              <Select 
                value={formData.driverId || 'none'} 
                onValueChange={(value) => setFormData({ ...formData, driverId: value === 'none' ? '' : value })}
              >
                <SelectTrigger>
                  <SelectValue placeholder={t('selectDriver')} />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="none">{t('noDriver')}</SelectItem>
                  {drivers
                    .filter(d => !editingBus || d.branchId === editingBus.branchId)
                    .map((driver) => (
                      <SelectItem key={driver.id} value={driver.id}>
                        {driver.driverName}
                      </SelectItem>
                    ))}
                </SelectContent>
              </Select>
            </div>
          </div>

          <DialogFooter>
            <Button variant="outline" onClick={handleCloseDialog} disabled={submitting}>
              {tCommon('cancel')}
            </Button>
            <Button onClick={handleSubmit} disabled={submitting}>
              {submitting ? t('saving') : (editingBus ? tCommon('save') : tCommon('create'))}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation Dialog */}
      <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>{t('deleteBus')}</AlertDialogTitle>
            <AlertDialogDescription>
              {busToDelete && t('deleteConfirm', { name: busToDelete.busName })}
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
