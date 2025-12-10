# NanoKids Frontend CRUD Operations Guide

## Complete Step-by-Step Guide for Creating CRUD Pages in Tenant App

This guide provides detailed instructions for implementing full CRUD operations in the NanoKids tenant frontend application, using the **Classes** page as a reference implementation. **Arabic localization is required for all pages.**

---

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Step 1: Define TypeScript Types in API Client](#step-1-define-typescript-types-in-api-client)
3. [Step 2: Create API Service](#step-2-create-api-service)
4. [Step 3: Export from API Client](#step-3-export-from-api-client)
5. [Step 4: Add Translation Keys](#step-4-add-translation-keys)
6. [Step 5: Create CRUD Page Component](#step-5-create-crud-page-component)
7. [Step 6: Implement Arabic Localization](#step-6-implement-arabic-localization)
8. [Complete Example Reference](#complete-example-reference)
9. [Best Practices](#best-practices)

---

## Architecture Overview

NanoKids frontend follows a **monorepo structure** with clear separation of concerns:

```
frontend/
├── apps/
│   └── tenant-app/              # Tenant portal (Next.js 15)
│       ├── src/
│       │   ├── app/             # Pages (App Router)
│       │   │   ├── classes/     # Example: Classes CRUD
│       │   │   ├── students/    # Students CRUD
│       │   │   └── ...
│       │   ├── components/      # Shared UI components
│       │   │   ├── ui/          # shadcn/ui components
│       │   │   ├── AppLayout.tsx
│       │   │   └── BranchSelector.tsx
│       │   └── lib/
│       │       └── api-client.ts # API client hook
│       └── messages/            # i18n translations
│           ├── en.json          # English translations
│           └── ar.json          # Arabic translations
│
└── packages/
    └── api-client/              # Shared API client library
        └── src/
            ├── client.ts        # Base ApiClient class
            ├── types.ts         # Shared TypeScript types
            ├── classes.ts       # ClassService
            ├── branches.ts      # BranchService
            └── index.ts         # Public exports
```

### Tech Stack
- **Framework**: Next.js 15.5.7 (App Router)
- **Language**: TypeScript 5.9.3
- **Styling**: Tailwind CSS + shadcn/ui
- **State**: React hooks (useState, useEffect)
- **API**: Axios via @nanokids/api-client
- **i18n**: next-intl 4.5.8
- **Locales**: English (en), Arabic (ar)

### Key Principles
- **Type Safety**: All API responses and requests are typed
- **Result Pattern**: Backend returns `Result<T>` for consistent error handling
- **Optimistic UI**: Show loading states, disable buttons during operations
- **Bilingual**: All text must support English and Arabic
- **Responsive**: Mobile-first design with Tailwind breakpoints
- **Component Reuse**: Use shadcn/ui components for consistency

---

## Step 1: Define TypeScript Types in API Client

**Location**: `frontend/packages/api-client/src/yourentity.ts`

### 1.1 Create Entity Types

```typescript
// Import base types
import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ========================================
// DTOs (Data Transfer Objects)
// ========================================

/**
 * YourEntity read DTO - matches backend ClassDto
 */
export interface YourEntityDto {
  id: string;
  name: string;
  description?: string;
  capacity: number;
  status: 'Active' | 'Inactive' | 'Pending';
  isActive: boolean;
  branchId: string;
  branchName: string;
  relatedEntityId?: string;
  relatedEntityName?: string;
  childCount: number;
  createdAt: string;
  updatedAt: string;
}

/**
 * Create DTO - for POST requests
 */
export interface CreateYourEntityDto {
  name: string;
  description?: string;
  capacity: number;
  status: 'Active' | 'Inactive' | 'Pending';
  branchId: string;
  relatedEntityId?: string;
  isActive?: boolean;
}

/**
 * Update DTO - for PUT requests
 */
export interface UpdateYourEntityDto {
  name: string;
  description?: string;
  capacity: number;
  status: 'Active' | 'Inactive' | 'Pending';
  relatedEntityId?: string;
  isActive: boolean;
}

/**
 * Query parameters for list endpoint
 */
export interface GetYourEntitiesParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  status?: string;
  isActive?: boolean;
  searchTerm?: string;
}
```

### 1.2 Type Design Guidelines

✅ **DO:**
- Use `string` for IDs (Guid from backend)
- Use `string` for dates (ISO 8601 format)
- Use `?` for optional fields
- Match backend enum names exactly
- Use string union types for enums: `'Active' | 'Inactive'`
- Include all fields from backend DTOs

❌ **DON'T:**
- Don't use `any` type
- Don't use `Date` objects (backend sends strings)
- Don't create mismatches with backend types
- Don't omit fields that exist in backend

---

## Step 2: Create API Service

**Location**: `frontend/packages/api-client/src/yourentity.ts`

### 2.1 Service Class Implementation

```typescript
/**
 * Service for YourEntity CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
export class YourEntityService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  // ========================================
  // READ Operations
  // ========================================

  /**
   * Get paginated list of entities with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getYourEntities(params?: GetYourEntitiesParams): Promise<Result<PagedResult<YourEntityDto>>> {
    // Build query string from parameters
    const queryParams = new URLSearchParams();
    
    if (params?.pageNumber) queryParams.append('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());
    if (params?.branchId) queryParams.append('branchId', params.branchId);
    if (params?.status) queryParams.append('status', params.status);
    if (params?.isActive !== undefined) queryParams.append('isActive', params.isActive.toString());
    if (params?.searchTerm) queryParams.append('searchTerm', params.searchTerm);

    const query = queryParams.toString();
    const url = query ? `/api/yourentities?${query}` : '/api/yourentities';
    
    const { data } = await this.client.get<Result<PagedResult<YourEntityDto>>>(url);
    return data;
  }

  /**
   * Get a specific entity by ID.
   * @param id Entity ID (Guid)
   * @returns Single entity wrapped in Result<T>
   */
  async getYourEntityById(id: string): Promise<Result<YourEntityDto>> {
    const { data } = await this.client.get<Result<YourEntityDto>>(`/api/yourentities/${id}`);
    return data;
  }

  // ========================================
  // CREATE Operation
  // ========================================

  /**
   * Create a new entity.
   * @param dto Create data transfer object
   * @returns Created entity wrapped in Result<T>
   */
  async createYourEntity(dto: CreateYourEntityDto): Promise<Result<YourEntityDto>> {
    const { data } = await this.client.post<Result<YourEntityDto>>('/api/yourentities', dto);
    return data;
  }

  // ========================================
  // UPDATE Operation
  // ========================================

  /**
   * Update an existing entity.
   * @param id Entity ID to update
   * @param dto Update data transfer object
   * @returns Updated entity wrapped in Result<T>
   */
  async updateYourEntity(id: string, dto: UpdateYourEntityDto): Promise<Result<YourEntityDto>> {
    const { data } = await this.client.put<Result<YourEntityDto>>(`/api/yourentities/${id}`, dto);
    return data;
  }

  // ========================================
  // DELETE Operation
  // ========================================

  /**
   * Delete an entity (soft delete).
   * @param id Entity ID to delete
   * @returns Success result
   */
  async deleteYourEntity(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/yourentities/${id}`);
    return data;
  }
}
```

### 2.2 Service Guidelines

✅ **DO:**
- Extend `ApiClient` base class
- Use async/await syntax
- Return `Result<T>` types
- Build query strings for GET parameters
- Add JSDoc comments for IntelliSense
- Handle both paginated and single results

❌ **DON'T:**
- Don't catch errors (ApiClient interceptor handles this)
- Don't transform data (use backend format)
- Don't add business logic (keep it in components)

---

## Step 3: Export from API Client

**Location**: `frontend/packages/api-client/src/index.ts`

### 3.1 Update Main Client Class

Add your service to the `NanoKidsApiClient`:

```typescript
import { YourEntityService } from './yourentity';

export class NanoKidsApiClient {
  public masterAuth: MasterAuthService;
  public tenantAuth: TenantAuthService;
  public tenants: TenantService;
  public branches: BranchService;
  public classes: ClassService;
  public yourEntity: YourEntityService;  // Add this
  
  constructor(config: ApiClientConfig) {
    this.masterAuth = new MasterAuthService(config);
    this.tenantAuth = new TenantAuthService(config);
    this.tenants = new TenantService(config);
    this.branches = new BranchService(config);
    this.classes = new ClassService(config);
    this.yourEntity = new YourEntityService(config);  // Add this
  }
}
```

### 3.2 Export Types

Add to the exports section:

```typescript
// Export YourEntity types and service
export { YourEntityService } from './yourentity';
export type { 
  YourEntityDto, 
  CreateYourEntityDto, 
  UpdateYourEntityDto,
  GetYourEntitiesParams 
} from './yourentity';
```

### 3.3 Build API Client

```bash
cd frontend/packages/api-client
pnpm build

# Or from frontend root
pnpm build --filter @nanokids/api-client
```

---

## Step 4: Add Translation Keys

### 4.1 Add English Translations

**Location**: `frontend/apps/tenant-app/messages/en.json`

Add a new section for your entity:

```json
{
  "yourentities": {
    "title": "Your Entities",
    "addYourEntity": "Add Entity",
    "editYourEntity": "Edit Entity",
    "deleteYourEntity": "Delete Entity",
    "createNewYourEntity": "Create New Entity",
    "noYourEntities": "No entities found",
    
    "entityName": "Entity Name",
    "description": "Description",
    "capacity": "Capacity",
    "status": "Status",
    "branch": "Branch",
    "relatedEntity": "Related Entity",
    "actions": "Actions",
    
    "statusActive": "Active",
    "statusInactive": "Inactive",
    "statusPending": "Pending",
    
    "searchPlaceholder": "Search entities...",
    "allBranches": "All Branches",
    "allStatuses": "All Statuses",
    "refresh": "Refresh",
    
    "perPage": "per page",
    "showingResults": "Showing {from} to {to} of {total} results",
    "first": "First",
    "previous": "Previous",
    "next": "Next",
    "last": "Last",
    
    "nameRequired": "Entity name is required",
    "nameMaxLength": "Name cannot exceed 128 characters",
    "descriptionMaxLength": "Description cannot exceed 512 characters",
    "capacityMin": "Capacity must be at least 1",
    "capacityMax": "Capacity cannot exceed 100",
    "branchRequired": "Branch is required",
    
    "createSuccess": "Entity created successfully",
    "updateSuccess": "Entity updated successfully",
    "deleteSuccess": "Entity deleted successfully",
    "createError": "Failed to create entity",
    "updateError": "Failed to update entity",
    "deleteError": "Failed to delete entity",
    
    "deleteConfirm": "Are you sure you want to delete \"{name}\"?",
    "saving": "Saving...",
    "deleting": "Deleting...",
    "optional": "Optional"
  }
}
```

### 4.2 Add Arabic Translations

**Location**: `frontend/apps/tenant-app/messages/ar.json`

Add matching Arabic translations:

```json
{
  "yourentities": {
    "title": "الكيانات",
    "addYourEntity": "إضافة كيان",
    "editYourEntity": "تعديل كيان",
    "deleteYourEntity": "حذف كيان",
    "createNewYourEntity": "إنشاء كيان جديد",
    "noYourEntities": "لا يوجد كيانات",
    
    "entityName": "اسم الكيان",
    "description": "الوصف",
    "capacity": "السعة",
    "status": "الحالة",
    "branch": "الفرع",
    "relatedEntity": "كيان مرتبط",
    "actions": "الإجراءات",
    
    "statusActive": "نشط",
    "statusInactive": "غير نشط",
    "statusPending": "قيد الانتظار",
    
    "searchPlaceholder": "البحث عن كيانات...",
    "allBranches": "جميع الفروع",
    "allStatuses": "جميع الحالات",
    "refresh": "تحديث",
    
    "perPage": "في الصفحة",
    "showingResults": "عرض {from} إلى {to} من أصل {total} نتيجة",
    "first": "الأول",
    "previous": "السابق",
    "next": "التالي",
    "last": "الأخير",
    
    "nameRequired": "اسم الكيان مطلوب",
    "nameMaxLength": "لا يمكن أن يتجاوز الاسم 128 حرف",
    "descriptionMaxLength": "لا يمكن أن يتجاوز الوصف 512 حرف",
    "capacityMin": "السعة يجب أن تكون على الأقل 1",
    "capacityMax": "لا يمكن أن تتجاوز السعة 100",
    "branchRequired": "الفرع مطلوب",
    
    "createSuccess": "تم إنشاء الكيان بنجاح",
    "updateSuccess": "تم تحديث الكيان بنجاح",
    "deleteSuccess": "تم حذف الكيان بنجاح",
    "createError": "فشل إنشاء الكيان",
    "updateError": "فشل تحديث الكيان",
    "deleteError": "فشل حذف الكيان",
    
    "deleteConfirm": "هل أنت متأكد من حذف \"{name}\"؟",
    "saving": "جاري الحفظ...",
    "deleting": "جاري الحذف...",
    "optional": "اختياري"
  }
}
```

### 4.3 Common Arabic Translations Reference

| English | Arabic | Context |
|---------|--------|---------|
| Add | إضافة | Button text |
| Edit | تعديل | Button text |
| Delete | حذف | Button text |
| Create | إنشاء | Button text |
| Save | حفظ | Button text |
| Cancel | إلغاء | Button text |
| Search | بحث | Button text |
| Refresh | تحديث | Button text |
| Loading... | جاري التحميل... | Loading state |
| Saving... | جاري الحفظ... | Saving state |
| No data found | لا توجد بيانات | Empty state |
| Active | نشط | Status |
| Inactive | غير نشط | Status |
| Required | مطلوب | Validation |
| Optional | اختياري | Form field |

---

## Step 5: Create CRUD Page Component

**Location**: `frontend/apps/tenant-app/src/app/yourentities/page.tsx`

### 5.1 Complete Page Template

```typescript
'use client';

import { useEffect, useState } from 'react';
import { useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, Package } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Badge } from '@/components/ui/badge';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { useApiClient } from '@/lib/api-client';
import { BranchSelector } from '@/components/BranchSelector';
import type { YourEntityDto, CreateYourEntityDto, UpdateYourEntityDto } from '@nanokids/api-client';

// ========================================
// Constants
// ========================================

const STATUS_OPTIONS = [
  { value: 'Active', label: 'Active' },
  { value: 'Inactive', label: 'Inactive' },
  { value: 'Pending', label: 'Pending' },
];

// ========================================
// Type Definitions
// ========================================

interface FormData {
  name: string;
  description: string;
  capacity: number;
  status: 'Active' | 'Inactive' | 'Pending';
  branchId: string;
  relatedEntityId: string;
  isActive: boolean;
}

interface FormErrors {
  [key: string]: string;
}

// ========================================
// Main Component
// ========================================

export default function YourEntitiesPage() {
  // Translations
  const t = useTranslations('yourentities');
  const tCommon = useTranslations('common');
  
  // API Client
  const apiClient = useApiClient();
  
  // ========================================
  // State Management
  // ========================================
  
  // Data state
  const [entities, setEntities] = useState<YourEntityDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [totalCount, setTotalCount] = useState(0);
  
  // Pagination state
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  
  // Filter state
  const [searchTerm, setSearchTerm] = useState('');
  const [filterBranchId, setFilterBranchId] = useState<string>('');
  const [filterStatus, setFilterStatus] = useState<string>('');
  const [filterActive, setFilterActive] = useState<boolean | ''>('');
  
  // Dialog state
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingEntity, setEditingEntity] = useState<YourEntityDto | null>(null);
  const [formData, setFormData] = useState<FormData>({
    name: '',
    description: '',
    capacity: 20,
    status: 'Active',
    branchId: '',
    relatedEntityId: '',
    isActive: true,
  });
  const [formErrors, setFormErrors] = useState<FormErrors>({});
  const [submitting, setSubmitting] = useState(false);

  // ========================================
  // Data Loading
  // ========================================

  const loadEntities = async () => {
    try {
      setLoading(true);
      const result = await apiClient.yourEntity.getYourEntities({
        pageNumber: page + 1,
        pageSize: rowsPerPage,
        searchTerm: searchTerm || undefined,
        branchId: (filterBranchId && filterBranchId !== '__all__') ? filterBranchId : undefined,
        status: filterStatus || undefined,
        isActive: filterActive === '' ? undefined : filterActive,
      });

      if (result.success && result.data) {
        setEntities(result.data.items);
        setTotalCount(result.data.totalCount);
      } else {
        console.error('Failed to load entities:', result.error);
      }
    } catch (error) {
      console.error('Failed to load entities:', error);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadEntities();
  }, [page, rowsPerPage, searchTerm, filterBranchId, filterStatus, filterActive]);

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

  const handleOpenDialog = (entity?: YourEntityDto) => {
    if (entity) {
      // Edit mode
      setEditingEntity(entity);
      setFormData({
        name: entity.name,
        description: entity.description || '',
        capacity: entity.capacity,
        status: entity.status,
        branchId: entity.branchId,
        relatedEntityId: entity.relatedEntityId || '',
        isActive: entity.isActive,
      });
    } else {
      // Create mode
      setEditingEntity(null);
      setFormData({
        name: '',
        description: '',
        capacity: 20,
        status: 'Active',
        branchId: '',
        relatedEntityId: '',
        isActive: true,
      });
    }
    setFormErrors({});
    setDialogOpen(true);
  };

  const handleCloseDialog = () => {
    setDialogOpen(false);
    setEditingEntity(null);
    setFormErrors({});
  };

  // ========================================
  // Form Validation
  // ========================================

  const validateForm = (): boolean => {
    const errors: FormErrors = {};

    // Name validation
    if (!formData.name.trim()) {
      errors.name = t('nameRequired');
    } else if (formData.name.length > 128) {
      errors.name = t('nameMaxLength');
    }

    // Description validation
    if (formData.description && formData.description.length > 512) {
      errors.description = t('descriptionMaxLength');
    }

    // Capacity validation
    if (formData.capacity < 1) {
      errors.capacity = t('capacityMin');
    } else if (formData.capacity > 100) {
      errors.capacity = t('capacityMax');
    }

    // Branch validation (only for create)
    if (!editingEntity && !formData.branchId) {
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

      if (editingEntity) {
        // UPDATE
        const updateData: UpdateYourEntityDto = {
          name: formData.name,
          description: formData.description || undefined,
          capacity: formData.capacity,
          status: formData.status,
          relatedEntityId: formData.relatedEntityId || undefined,
          isActive: formData.isActive,
        };

        const result = await apiClient.yourEntity.updateYourEntity(editingEntity.id, updateData);
        
        if (result.success) {
          await loadEntities();
          handleCloseDialog();
          // Show success toast (optional)
          alert(t('updateSuccess'));
        } else {
          alert(result.error || t('updateError'));
        }
      } else {
        // CREATE
        const createData: CreateYourEntityDto = {
          name: formData.name,
          description: formData.description || undefined,
          capacity: formData.capacity,
          status: formData.status,
          branchId: formData.branchId,
          relatedEntityId: formData.relatedEntityId || undefined,
          isActive: formData.isActive,
        };

        const result = await apiClient.yourEntity.createYourEntity(createData);
        
        if (result.success) {
          await loadEntities();
          handleCloseDialog();
          alert(t('createSuccess'));
        } else {
          if (result.validationErrors) {
            alert(result.validationErrors.join('\n'));
          } else {
            alert(result.error || t('createError'));
          }
        }
      }
    } catch (error: any) {
      console.error('Failed to save entity:', error);
      alert(error?.error || t(editingEntity ? 'updateError' : 'createError'));
    } finally {
      setSubmitting(false);
    }
  };

  const handleDelete = async (entity: YourEntityDto) => {
    const confirmed = confirm(t('deleteConfirm', { name: entity.name }));
    if (!confirmed) return;

    try {
      const result = await apiClient.yourEntity.deleteYourEntity(entity.id);
      
      if (result.success) {
        await loadEntities();
        alert(t('deleteSuccess'));
      } else {
        alert(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete entity:', error);
      alert(error?.error || t('deleteError'));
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
          <Package className="h-8 w-8 text-green-600" />
          <h1 className="text-3xl font-bold text-gray-900">{t('title')}</h1>
        </div>
        <Button onClick={() => handleOpenDialog()}>
          <Plus className="mr-2 h-4 w-4" />
          {t('addYourEntity')}
        </Button>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="pt-6">
          <div className="grid grid-cols-1 md:grid-cols-5 gap-4">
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
            <div>
              <BranchSelector
                value={filterBranchId}
                onChange={(value) => setFilterBranchId(value)}
                allowAll={true}
                placeholder={t('allBranches')}
              />
            </div>

            {/* Status Filter */}
            <div>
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
                  <SelectItem value="Pending">{t('statusPending')}</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Refresh Button */}
            <div className="flex justify-end">
              <Button variant="outline" size="icon" onClick={loadEntities} disabled={loading}>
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
                <TableHead>{t('entityName')}</TableHead>
                <TableHead>{t('capacity')}</TableHead>
                <TableHead>{t('status')}</TableHead>
                <TableHead>{t('branch')}</TableHead>
                <TableHead className="text-right">{t('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={5} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : entities.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={5} className="text-center py-8 text-gray-500">
                    {t('noYourEntities')}
                  </TableCell>
                </TableRow>
              ) : (
                entities.map((entity) => (
                  <TableRow key={entity.id}>
                    <TableCell>
                      <div>
                        <p className="font-medium">{entity.name}</p>
                        {entity.description && (
                          <p className="text-sm text-gray-500">{entity.description}</p>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>{entity.capacity}</TableCell>
                    <TableCell>
                      <Badge variant={entity.status === 'Active' ? 'default' : 'secondary'}>
                        {t(`status${entity.status}`)}
                      </Badge>
                    </TableCell>
                    <TableCell>{entity.branchName}</TableCell>
                    <TableCell className="text-right">
                      <div className="flex justify-end gap-2">
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleOpenDialog(entity)}
                        >
                          <Pencil className="h-4 w-4" />
                        </Button>
                        <Button 
                          variant="ghost" 
                          size="sm" 
                          onClick={() => handleDelete(entity)}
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
          {!loading && entities.length > 0 && (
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
              {editingEntity ? t('editYourEntity') : t('createNewYourEntity')}
            </DialogTitle>
          </DialogHeader>
          
          <div className="grid gap-4 py-4">
            {/* Name Field */}
            <div className="grid gap-2">
              <Label htmlFor="name">{t('entityName')} *</Label>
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

            {/* Description Field */}
            <div className="grid gap-2">
              <Label htmlFor="description">{t('description')} ({t('optional')})</Label>
              <Input
                id="description"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                className={formErrors.description ? 'border-red-500' : ''}
              />
              {formErrors.description && (
                <p className="text-sm text-red-500">{formErrors.description}</p>
              )}
            </div>

            {/* Capacity Field */}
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
              {formErrors.capacity && (
                <p className="text-sm text-red-500">{formErrors.capacity}</p>
              )}
            </div>

            {/* Status Field */}
            <div className="grid gap-2">
              <Label htmlFor="status">{t('status')} *</Label>
              <Select 
                value={formData.status} 
                onValueChange={(value) => setFormData({ ...formData, status: value as any })}
              >
                <SelectTrigger>
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="Active">{t('statusActive')}</SelectItem>
                  <SelectItem value="Inactive">{t('statusInactive')}</SelectItem>
                  <SelectItem value="Pending">{t('statusPending')}</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Branch Field (only for create) */}
            {!editingEntity && (
              <div className="grid gap-2">
                <Label htmlFor="branchId">{t('branch')} *</Label>
                <BranchSelector
                  value={formData.branchId}
                  onChange={(value) => setFormData({ ...formData, branchId: value })}
                  className={formErrors.branchId ? 'border-red-500' : ''}
                />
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
              {submitting ? t('saving') : (editingEntity ? tCommon('save') : tCommon('create'))}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
```

### 5.2 Page Component Guidelines

✅ **DO:**
- Use `'use client'` directive for interactive pages
- Import `useTranslations` from `next-intl`
- Use shadcn/ui components for consistency
- Implement pagination with query parameters
- Show loading states during API calls
- Validate forms before submission
- Display error messages to users
- Use TypeScript interfaces for type safety
- Handle both create and update in one dialog
- Disable buttons during operations

❌ **DON'T:**
- Don't use hardcoded English text
- Don't skip loading states
- Don't ignore validation errors
- Don't use inline styles (use Tailwind classes)
- Don't catch errors without showing them to user

---

## Step 6: Implement Arabic Localization

### 6.1 Use Translation Hook

At the top of your component:

```typescript
import { useTranslations } from 'next-intl';

export default function YourEntitiesPage() {
  const t = useTranslations('yourentities');
  const tCommon = useTranslations('common');
  
  // Use translations
  const title = t('title');                    // "Your Entities" / "الكيانات"
  const addButton = t('addYourEntity');        // "Add Entity" / "إضافة كيان"
}
```

### 6.2 Translation Patterns

**Simple Text**:
```typescript
<h1>{t('title')}</h1>
<Button>{t('addYourEntity')}</Button>
<Label>{t('entityName')} *</Label>
```

**With Parameters**:
```typescript
// In en.json: "Showing {from} to {to} of {total} results"
// In ar.json: "عرض {from} إلى {to} من أصل {total} نتيجة"
<div>
  {t('showingResults', {
    from: page * rowsPerPage + 1,
    to: Math.min((page + 1) * rowsPerPage, totalCount),
    total: totalCount
  })}
</div>
```

**Confirm Dialogs**:
```typescript
// In en.json: "Are you sure you want to delete \"{name}\"?"
// In ar.json: "هل أنت متأكد من حذف \"{name}\"؟"
const confirmed = confirm(t('deleteConfirm', { name: entity.name }));
```

**Error Messages**:
```typescript
// Use translation keys for validation errors
if (!formData.name.trim()) {
  errors.name = t('nameRequired');
}
```

**Status Badges**:
```typescript
// Translate dynamic values
<Badge>{t(`status${entity.status}`)}</Badge>
// Looks up: statusActive, statusInactive, statusPending
```

### 6.3 RTL Support

The layout automatically handles RTL for Arabic:

- Sidebar moves to the right
- Text aligns to the right
- Icons flip horizontally
- Padding and margins reverse
- Tables render right-to-left

**No extra code needed** - handled by `LocaleProvider` and CSS.

### 6.4 Testing Localization

**Test in Browser**:
1. Open http://localhost:3002
2. Login to tenant app
3. Click globe icon in header
4. Select "🇸🇦 العربية"
5. Verify all text is in Arabic
6. Check RTL layout (sidebar on right)
7. Test CRUD operations in Arabic

**Common Issues**:
- **Missing translation**: Shows the key instead of text → Add to en.json and ar.json
- **Wrong direction**: Text not RTL → Check `html[dir="rtl"]` in browser DevTools
- **Hardcoded text**: English appears in Arabic mode → Replace with `t('key')`

---

## Complete Example Reference

### Class Entity (Reference Implementation)

The **Classes** page demonstrates all CRUD patterns with Arabic localization:

**Files Structure**:
```
frontend/
├── packages/
│   └── api-client/src/
│       ├── classes.ts                    ✅ ClassService, DTOs, types
│       └── index.ts                      ✅ Export ClassService
│
└── apps/tenant-app/
    ├── src/
    │   ├── app/classes/
    │   │   └── page.tsx                  ✅ Full CRUD page with i18n
    │   ├── components/
    │   │   ├── BranchSelector.tsx        ✅ Reusable branch dropdown
    │   │   └── AppLayout.tsx             ✅ Layout with RTL support
    │   └── lib/
    │       └── api-client.ts             ✅ API client hook
    └── messages/
        ├── en.json                       ✅ English translations
        └── ar.json                       ✅ Arabic translations
```

**Key Features Demonstrated**:
- ✅ Full CRUD operations (Create, Read, Update, Delete)
- ✅ Pagination with customizable page size
- ✅ Filtering by branch, status, search term
- ✅ Form validation with error messages
- ✅ Loading states and disabled buttons
- ✅ Modal dialog for create/edit
- ✅ Confirmation dialog for delete
- ✅ Arabic localization with useTranslations
- ✅ RTL layout support
- ✅ TypeScript type safety
- ✅ shadcn/ui components
- ✅ Responsive design (mobile + desktop)

---

## Best Practices

### Code Quality

✅ **DO:**
- Use TypeScript for all files
- Add JSDoc comments for complex functions
- Extract constants (STATUS_OPTIONS, PAGE_SIZES)
- Use meaningful variable names
- Keep components under 500 lines (split if larger)
- Handle all error cases
- Show user-friendly error messages
- Use semantic HTML elements
- Follow React hooks rules

❌ **DON'T:**
- Don't use `any` type
- Don't ignore TypeScript errors
- Don't mix Arabic and English in code
- Don't skip accessibility attributes
- Don't use console.log in production

### Performance

✅ **DO:**
- Use `useEffect` dependencies correctly
- Debounce search inputs (300ms)
- Memoize expensive calculations with `useMemo`
- Lazy load large components
- Optimize images and icons
- Use pagination for large datasets

❌ **DON'T:**
- Don't load all data at once
- Don't re-render unnecessarily
- Don't fetch data on every keystroke
- Don't block the UI during operations

### User Experience

✅ **DO:**
- Show loading spinners
- Disable buttons during operations
- Display success/error feedback
- Validate forms before submission
- Provide clear error messages
- Use confirmation dialogs for destructive actions
- Keep UI responsive (mobile-first)
- Support keyboard navigation

❌ **DON'T:**
- Don't submit forms without validation
- Don't delete without confirmation
- Don't hide errors from users
- Don't use technical error messages

### Internationalization

✅ **DO:**
- Use `useTranslations` for ALL text
- Add both English and Arabic translations
- Test with both languages
- Use parameter substitution for dynamic text
- Keep translations in sync
- Use RTL-safe CSS (flexbox, grid)

❌ **DON'T:**
- Don't hardcode English text
- Don't skip Arabic translations
- Don't use directional CSS (left/right)
- Don't assume text length (Arabic is longer)

---

## Summary Checklist

When implementing CRUD for a new entity, complete these steps:

- [ ] **Step 1**: Define TypeScript types in `packages/api-client/src/yourentity.ts`
- [ ] **Step 2**: Create API service class extending `ApiClient`
- [ ] **Step 3**: Export types and service from `packages/api-client/src/index.ts`
- [ ] **Step 4**: Build api-client: `pnpm build --filter @nanokids/api-client`
- [ ] **Step 5**: Add English translations to `messages/en.json`
- [ ] **Step 6**: Add Arabic translations to `messages/ar.json`
- [ ] **Step 7**: Create page at `src/app/yourentities/page.tsx`
- [ ] **Step 8**: Import `useTranslations` and use `t()` for ALL text
- [ ] **Step 9**: Implement data loading with pagination
- [ ] **Step 10**: Implement filters (search, branch, status)
- [ ] **Step 11**: Create form dialog for create/update
- [ ] **Step 12**: Add form validation with translated errors
- [ ] **Step 13**: Implement delete with confirmation
- [ ] **Step 14**: Add to navigation in `AppLayout.tsx`
- [ ] **Step 15**: Test with English and Arabic
- [ ] **Step 16**: Test CRUD operations (create, read, update, delete)
- [ ] **Step 17**: Test pagination and filtering
- [ ] **Step 18**: Test RTL layout in Arabic mode
- [ ] **Step 19**: Build and verify no TypeScript errors

---

## Additional Resources

### shadcn/ui Components Used
- `Button` - Actions and form submissions
- `Card` - Content containers
- `Dialog` - Modal dialogs for create/edit
- `Input` - Text input fields
- `Label` - Form field labels
- `Select` - Dropdown selections
- `Badge` - Status indicators
- `Table` - Data tables
- `TableHeader`, `TableBody`, `TableRow`, `TableCell` - Table structure

### Icons (lucide-react)
- `Plus` - Add/create actions
- `Search` - Search functionality
- `RefreshCw` - Refresh data
- `Pencil` - Edit actions
- `Trash2` - Delete actions
- `Package`, `School`, `Users` - Page icons

### Useful Hooks
- `useState` - Local state management
- `useEffect` - Side effects and data loading
- `useTranslations` - i18n translations
- `useApiClient` - API client instance

### TypeScript Tips
- Always define interfaces for form data
- Use string union types for enums
- Mark optional fields with `?`
- Use `string` for dates and IDs (not Date or number)
- Import types with `import type` syntax

---

## Need Help?

Refer to the **Classes** page implementation (`apps/tenant-app/src/app/classes/page.tsx`) for a complete working example of all patterns described in this guide.

**Key Reference Files**:
- `packages/api-client/src/classes.ts` - API service
- `apps/tenant-app/src/app/classes/page.tsx` - Full CRUD page
- `apps/tenant-app/messages/en.json` - English translations
- `apps/tenant-app/messages/ar.json` - Arabic translations
- `apps/tenant-app/src/components/BranchSelector.tsx` - Reusable component
