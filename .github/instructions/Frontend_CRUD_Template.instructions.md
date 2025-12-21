# NanoKids Frontend CRUD Page Template

## Reference: Buses Page Implementation

This document provides a comprehensive template for creating CRUD pages in the NanoKids Tenant App, using the **Buses page** as the reference implementation.

---

## Quick Reference

| Section | Description |
|---------|-------------|
| [File Location](#file-location) | Where to create new CRUD pages |
| [Imports](#required-imports) | All necessary imports |
| [State Structure](#state-management) | State variables pattern |
| [API Patterns](#data-loading-patterns) | Loading and refreshing data |
| [Branch Logic](#branch-filtering-logic) | Multi-branch filtering |
| [Form Handling](#form-handling) | Create/Edit dialogs |
| [Delete Flow](#delete-confirmation) | Delete with confirmation |
| [Translations](#translation-template) | i18n keys template |

---

## File Location

```
src/app/dashboard/[entity-name]/page.tsx
```

Example: `src/app/dashboard/buses/page.tsx`

---

## Required Imports

```typescript
'use client';

// React & Navigation
import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';

// Internationalization
import { useLocale, useTranslations } from 'next-intl';

// Icons (choose appropriate icon)
import { Plus, Search, RefreshCw, Pencil, Trash2, Bus as EntityIcon } from 'lucide-react';

// Notifications
import { toast } from 'sonner';

// UI Components
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';

// API & Context
import { useApiClient } from '@/lib/api-client';
import { useBranchContext } from '@/contexts/BranchContext';
import { BranchSelector } from '@/components/BranchSelector';

// Types
import type { EntityDto, CreateEntityDto, UpdateEntityDto, BranchDto } from '@nanokids/api-client';
```

---

## State Management

### Form Data Interface

```typescript
interface EntityFormData {
  name: string;
  optionalField: string;
  branchId: string;
  relatedId: string;
}
```

### Complete State Structure

```typescript
export default function EntityPage() {
  // ====================
  // TRANSLATIONS
  // ====================
  const t = useTranslations('entityName');
  const tCommon = useTranslations('common');
  const locale = useLocale();
  
  // RTL Support Helper
  const getTableHeadClass = (baseClass = '') => {
    const arabicClass = locale === 'ar' ? 'text-align-last-right' : '';
    return baseClass ? `${baseClass} ${arabicClass}` : arabicClass;
  };
  
  // ====================
  // API & CONTEXT
  // ====================
  const apiClient = useApiClient();
  const { hasMultipleBranches, selectedBranches, isAllBranchesSelected } = useBranchContext();
  const router = useRouter();
  
  // ====================
  // DATA STATE
  // ====================
  const [items, setItems] = useState<EntityDto[]>([]);
  const [relatedItems, setRelatedItems] = useState<RelatedDto[]>([]);
  const [branches, setBranches] = useState<BranchDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  
  // ====================
  // PAGINATION STATE
  // ====================
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  
  // ====================
  // FILTER STATE
  // ====================
  const [searchTerm, setSearchTerm] = useState('');
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');
  
  // ====================
  // DIALOG STATE
  // ====================
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingItem, setEditingItem] = useState<EntityDto | null>(null);
  const [formData, setFormData] = useState<EntityFormData>({
    name: '',
    optionalField: '',
    branchId: '',
    relatedId: '',
  });
  const [formErrors, setFormErrors] = useState<Partial<Record<keyof EntityFormData, string>>>({});
  const [submitting, setSubmitting] = useState(false);
  
  // ====================
  // DELETE STATE
  // ====================
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [itemToDelete, setItemToDelete] = useState<EntityDto | null>(null);

  // ... rest of component
}
```

---

## Data Loading Patterns

### Primary Data Load

```typescript
const loadItems = async () => {
  try {
    setLoading(true);
    const result = await apiClient.entity.getEntities({
      pageNumber: page + 1,  // API is 1-indexed
      pageSize: rowsPerPage,
      searchTerm: searchTerm || undefined,
      branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
    });

    if (result.success && result.data) {
      setItems(result.data.items);
      setTotalCount(result.data.totalCount);
    } else {
      console.error('Failed to load items:', result.error);
    }
  } catch (error) {
    console.error('Failed to load items:', error);
  } finally {
    setLoading(false);
  }
};
```

### Related Data Load (for Dropdowns)

```typescript
const loadRelatedItems = async () => {
  try {
    const result = await apiClient.related.getAll({ pageSize: 1000 });
    if (result.success && result.data) {
      setRelatedItems(result.data.items);
    }
  } catch (error) {
    console.error('Failed to load related items:', error);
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
```

### useEffect Hooks

```typescript
// Initial load
useEffect(() => {
  loadBranches();
  loadRelatedItems();
  
  // Sync filter with branch context
  if (isAllBranchesSelected || selectedBranches.length > 1) {
    setFilterBranchId('__all__');
  } else if (selectedBranches.length === 1) {
    setFilterBranchId(selectedBranches[0]);
  }
}, []);

// Reload on filter/pagination changes
useEffect(() => {
  loadItems();
}, [page, rowsPerPage, searchTerm, filterBranchId]);

// Refresh on branch selection change (debounced)
useEffect(() => {
  const timer = setTimeout(() => {
    router.refresh();
    loadBranches();
    loadItems();
  }, 2000);

  return () => clearTimeout(timer);
}, [selectedBranches]);
```

---

## Branch Filtering Logic

### Context Properties

| Property | Type | Description |
|----------|------|-------------|
| `hasMultipleBranches` | `boolean` | User has 2+ branches OR 2+ selected |
| `selectedBranches` | `string[]` | Currently selected branch IDs |
| `isAllBranchesSelected` | `boolean` | "All Branches" is selected |

### Conditional UI Rendering

```typescript
// Show branch filter only when needed
{hasMultipleBranches && (
  <BranchSelector
    value={filterBranchId}
    onChange={(value) => setFilterBranchId(value)}
    allowAll={true}
    placeholder="All Branches"
    filterBySelected={true}
  />
)}

// Show branch column conditionally
{hasMultipleBranches && <TableHead>{t('branch')}</TableHead>}
{hasMultipleBranches && <TableCell>{item.branchName}</TableCell>}
```

### Auto-Select Branch on Create

```typescript
const handleOpenDialog = (item?: EntityDto) => {
  if (item) {
    // Edit mode
    setEditingItem(item);
    setFormData({
      name: item.name,
      branchId: item.branchId,
      relatedId: item.relatedId || '',
    });
  } else {
    // Create mode - auto-select if single branch
    const actualSelectedBranches = selectedBranches.filter(id => id !== '__all__');
    const autoSelectedBranch = !isAllBranchesSelected && actualSelectedBranches.length === 1 
      ? actualSelectedBranches[0] 
      : '';
    
    setEditingItem(null);
    setFormData({
      name: '',
      branchId: autoSelectedBranch,
      relatedId: '',
    });
  }
  setFormErrors({});
  setDialogOpen(true);
};
```

---

## Form Handling

### Validation

```typescript
const validateForm = (): boolean => {
  const errors: Partial<Record<keyof EntityFormData, string>> = {};

  if (!formData.name.trim()) {
    errors.name = t('nameRequired');
  } else if (formData.name.length > 128) {
    errors.name = t('nameMaxLength');
  }

  if (!editingItem && !formData.branchId) {
    errors.branchId = t('branchRequired');
  }

  setFormErrors(errors);
  return Object.keys(errors).length === 0;
};
```

### Submit Handler

```typescript
const handleSubmit = async () => {
  if (!validateForm()) return;

  try {
    setSubmitting(true);

    if (editingItem) {
      // UPDATE
      const updateData: UpdateEntityDto = {
        name: formData.name,
        relatedId: formData.relatedId || undefined,
      };

      const result = await apiClient.entity.update(editingItem.id, updateData);
      
      if (result.success) {
        await loadItems();
        handleCloseDialog();
        toast.success(t('updateSuccess'));
      } else {
        toast.error(result.error || t('updateError'));
      }
    } else {
      // CREATE
      const createData: CreateEntityDto = {
        name: formData.name,
        branchId: formData.branchId,
        relatedId: formData.relatedId || undefined,
      };

      const result = await apiClient.entity.create(createData);
      
      if (result.success) {
        await loadItems();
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
    toast.error(error?.error || t(editingItem ? 'updateError' : 'createError'));
  } finally {
    setSubmitting(false);
  }
};
```

---

## Delete Confirmation

### Delete Handler

```typescript
const handleDeleteClick = (item: EntityDto) => {
  // Optional: Pre-delete validation
  if (item.hasRelatedItems) {
    toast.error(t('deleteErrorRelated'));
    return;
  }

  setItemToDelete(item);
  setDeleteDialogOpen(true);
};

const confirmDelete = async () => {
  if (!itemToDelete) return;

  try {
    const result = await apiClient.entity.delete(itemToDelete.id);
    
    if (result.success) {
      await loadItems();
      toast.success(t('deleteSuccess'));
    } else {
      toast.error(result.error || t('deleteError'));
    }
  } catch (error: any) {
    toast.error(error?.error || t('deleteError'));
  } finally {
    setDeleteDialogOpen(false);
    setItemToDelete(null);
  }
};
```

### Delete Dialog Component

```typescript
<AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
  <AlertDialogContent>
    <AlertDialogHeader>
      <AlertDialogTitle>{t('deleteEntity')}</AlertDialogTitle>
      <AlertDialogDescription>
        {itemToDelete && t('deleteConfirm', { name: itemToDelete.name })}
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
```

---

## UI Component Patterns

### Page Header

```typescript
<div className="flex items-center justify-between">
  <div className="flex items-center gap-3">
    <EntityIcon className="h-8 w-8 text-green-600" />
    <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
  </div>
  <Button onClick={() => handleOpenDialog()}>
    <Plus className="mr-2 h-4 w-4" />
    {t('addEntity')}
  </Button>
</div>
```

### Filter Card

```typescript
<Card>
  <CardContent className="pt-6">
    <div className={`grid grid-cols-1 gap-4 ${hasMultipleBranches ? 'md:grid-cols-4' : 'md:grid-cols-3'}`}>
      {/* Search (spans 2 cols) */}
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
        <BranchSelector
          value={filterBranchId}
          onChange={(value) => setFilterBranchId(value)}
          allowAll={true}
          placeholder="All Branches"
          filterBySelected={true}
        />
      )}

      {/* Refresh */}
      <div className="flex justify-end">
        <Button variant="outline" size="icon" onClick={loadItems} disabled={loading}>
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
        </Button>
      </div>
    </div>
  </CardContent>
</Card>
```

### Data Table with RTL Support

```typescript
<Table>
  <TableHeader>
    <TableRow>
      <TableHead className={getTableHeadClass()}>{t('name')}</TableHead>
      <TableHead className={getTableHeadClass()}>{t('field2')}</TableHead>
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
    ) : items.length === 0 ? (
      <TableRow>
        <TableCell colSpan={hasMultipleBranches ? 4 : 3} className="text-center py-8 text-gray-500">
          {t('noItems')}
        </TableCell>
      </TableRow>
    ) : (
      items.map((item) => (
        <TableRow key={item.id}>
          <TableCell><p className="font-medium">{item.name}</p></TableCell>
          <TableCell>{item.field2 || <span className="text-gray-400">-</span>}</TableCell>
          {hasMultipleBranches && <TableCell>{item.branchName}</TableCell>}
          <TableCell className="text-right">
            <div className="flex justify-end gap-2">
              <Button variant="ghost" size="sm" onClick={() => handleOpenDialog(item)}>
                <Pencil className="h-4 w-4" />
              </Button>
              <Button variant="ghost" size="sm" onClick={() => handleDeleteClick(item)}>
                <Trash2 className="h-4 w-4 text-red-600" />
              </Button>
            </div>
          </TableCell>
        </TableRow>
      ))
    )}
  </TableBody>
</Table>
```

### Create/Edit Dialog

```typescript
<Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
  <DialogContent className="sm:max-w-[600px]">
    <DialogHeader>
      <DialogTitle>
        {editingItem ? t('editEntity') : t('createNewEntity')}
      </DialogTitle>
    </DialogHeader>
    
    <div className="grid gap-4 py-4">
      {/* Text Input */}
      <div className="grid gap-2">
        <Label htmlFor="name">{t('name')} *</Label>
        <Input
          id="name"
          value={formData.name}
          onChange={(e) => setFormData({ ...formData, name: e.target.value })}
          className={formErrors.name ? 'border-red-500' : ''}
        />
        {formErrors.name && <p className="text-sm text-red-500">{formErrors.name}</p>}
      </div>

      {/* Branch (Create only) */}
      {!editingItem && (
        <div className="grid gap-2">
          <Label htmlFor="branchId">{t('branch')} *</Label>
          {!hasMultipleBranches ? (
            <Input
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
          {formErrors.branchId && <p className="text-sm text-red-500">{formErrors.branchId}</p>}
        </div>
      )}

      {/* Dropdown Select */}
      <div className="grid gap-2">
        <Label>{t('relatedField')} ({t('optional')})</Label>
        <Select 
          value={formData.relatedId || 'none'} 
          onValueChange={(value) => setFormData({ ...formData, relatedId: value === 'none' ? '' : value })}
        >
          <SelectTrigger>
            <SelectValue placeholder={t('selectRelated')} />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value="none">{t('noSelection')}</SelectItem>
            {relatedItems
              .filter(r => !editingItem || r.branchId === editingItem.branchId)
              .map((item) => (
                <SelectItem key={item.id} value={item.id}>{item.name}</SelectItem>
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
        {submitting ? t('saving') : (editingItem ? tCommon('save') : tCommon('create'))}
      </Button>
    </DialogFooter>
  </DialogContent>
</Dialog>
```

---

## Pagination Component

```typescript
{!loading && items.length > 0 && (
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
        onValueChange={(value) => {
          setRowsPerPage(parseInt(value));
          setPage(0);
        }}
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
        <Button variant="outline" size="sm" onClick={() => setPage(0)} disabled={page === 0}>
          {t('first')}
        </Button>
        <Button variant="outline" size="sm" onClick={() => setPage(page - 1)} disabled={page === 0}>
          {t('previous')}
        </Button>
        <Button variant="outline" size="sm" onClick={() => setPage(page + 1)} 
          disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>
          {t('next')}
        </Button>
        <Button variant="outline" size="sm" 
          onClick={() => setPage(Math.ceil(totalCount / rowsPerPage) - 1)} 
          disabled={page >= Math.ceil(totalCount / rowsPerPage) - 1}>
          {t('last')}
        </Button>
      </div>
    </div>
  </div>
)}
```

---

## Translation Template

### English (`messages/en.json`)

```json
{
  "entityName": {
    "title": "Entities",
    "addEntity": "Add Entity",
    "editEntity": "Edit Entity",
    "deleteEntity": "Delete Entity",
    "createNewEntity": "Create New Entity",
    "noItems": "No entities found",
    
    "name": "Name",
    "field2": "Field 2",
    "branch": "Branch",
    "relatedField": "Related Field",
    "selectRelated": "Select related item",
    "noSelection": "None",
    
    "searchPlaceholder": "Search entities...",
    "perPage": "per page",
    "showingResults": "Showing {from} to {to} of {total} results",
    "first": "First",
    "previous": "Previous",
    "next": "Next",
    "last": "Last",
    
    "nameRequired": "Name is required",
    "nameMaxLength": "Name cannot exceed 128 characters",
    "branchRequired": "Branch is required",
    
    "createSuccess": "Entity created successfully",
    "updateSuccess": "Entity updated successfully",
    "deleteSuccess": "Entity deleted successfully",
    "createError": "Failed to create entity",
    "updateError": "Failed to update entity",
    "deleteError": "Failed to delete entity",
    "deleteConfirm": "Are you sure you want to delete \"{name}\"?",
    "delete": "Delete",
    
    "saving": "Saving...",
    "optional": "Optional"
  }
}
```

### Arabic (`messages/ar.json`)

```json
{
  "entityName": {
    "title": "الكيانات",
    "addEntity": "إضافة كيان",
    "editEntity": "تعديل كيان",
    "deleteEntity": "حذف كيان",
    "createNewEntity": "إنشاء كيان جديد",
    "noItems": "لا يوجد كيانات",
    
    "name": "الاسم",
    "field2": "الحقل 2",
    "branch": "الفرع",
    "relatedField": "الحقل المرتبط",
    "selectRelated": "اختر عنصر مرتبط",
    "noSelection": "بدون",
    
    "searchPlaceholder": "البحث عن كيانات...",
    "perPage": "في الصفحة",
    "showingResults": "عرض {from} إلى {to} من أصل {total} نتيجة",
    "first": "الأول",
    "previous": "السابق",
    "next": "التالي",
    "last": "الأخير",
    
    "nameRequired": "الاسم مطلوب",
    "nameMaxLength": "لا يمكن أن يتجاوز الاسم 128 حرف",
    "branchRequired": "الفرع مطلوب",
    
    "createSuccess": "تم إنشاء الكيان بنجاح",
    "updateSuccess": "تم تحديث الكيان بنجاح",
    "deleteSuccess": "تم حذف الكيان بنجاح",
    "createError": "فشل إنشاء الكيان",
    "updateError": "فشل تحديث الكيان",
    "deleteError": "فشل حذف الكيان",
    "deleteConfirm": "هل أنت متأكد من حذف \"{name}\"؟",
    "delete": "حذف",
    
    "saving": "جاري الحفظ...",
    "optional": "اختياري"
  }
}
```

---

## RTL/Arabic Support

### CSS Utility (in `globals.css`)

```css
.text-align-last-right {
  text-align-last: right;
}
```

### Usage in Component

```typescript
const locale = useLocale();

const getTableHeadClass = (baseClass = '') => {
  const arabicClass = locale === 'ar' ? 'text-align-last-right' : '';
  return baseClass ? `${baseClass} ${arabicClass}` : arabicClass;
};

// Usage
<TableHead className={getTableHeadClass()}>{t('name')}</TableHead>
<TableHead className={getTableHeadClass('text-center')}>{t('count')}</TableHead>
<TableHead className={getTableHeadClass('text-right')}>{tCommon('actions')}</TableHead>
```

---

## Checklist for New CRUD Pages

- [ ] Create `page.tsx` in `src/app/dashboard/[entity]/`
- [ ] Add `'use client'` directive
- [ ] Import all required dependencies
- [ ] Set up translations with `useTranslations`
- [ ] Create `getTableHeadClass` helper for RTL
- [ ] Initialize API client and branch context
- [ ] Define form data interface
- [ ] Set up all state variables
- [ ] Implement data loading functions
- [ ] Create useEffect hooks for data loading
- [ ] Implement form validation
- [ ] Create submit handler (create + update)
- [ ] Implement delete flow with confirmation
- [ ] Build Header, Filter Card, Table components
- [ ] Add pagination
- [ ] Create/Edit dialog
- [ ] Delete confirmation dialog
- [ ] Add English translations (`en.json`)
- [ ] Add Arabic translations (`ar.json`)
- [ ] Test CRUD operations
- [ ] Test branch filtering
- [ ] Test Arabic/RTL layout

---

## Reference Implementation

See **`src/app/dashboard/buses/page.tsx`** for the complete working example.

---

*Document Version: 2.0*  
*Reference: Buses Page*  
*Last Updated: December 2025*
