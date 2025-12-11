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
- **Notifications**: Sonner (toast notifications)
- **Locales**: English (en), Arabic (ar)

### Key Principles
- **Type Safety**: All API responses and requests are typed
- **Result Pattern**: Backend returns `Result<T>` for consistent error handling
- **Optimistic UI**: Show loading states, disable buttons during operations
- **Bilingual**: All text must support English and Arabic
- **Responsive**: Mobile-first design with Tailwind breakpoints
- **Component Reuse**: Use shadcn/ui components for consistency

### Branch Filtering System

NanoKids implements an intelligent branch filtering system across all CRUD pages (Classes, Students, Parents, Levels, Buses, Drivers):

#### **Default Behavior**
- **Default Selection**: "All Branches" is selected by default for all users
- **Auto-Sync**: Page filters automatically sync with the navbar branch selector
- **Smart Visibility**: Branch column and filter dropdown only appear when:
  - "All Branches" is selected, OR
  - 2 or more specific branches are selected
- **Single Branch**: When exactly 1 branch is selected, the branch UI is hidden for cleaner display

#### **How It Works**
1. **BranchContext** manages global branch selection state from navbar:
   - `selectedBranches`: Array of selected branch IDs
   - `isAllBranchesSelected`: Boolean flag for "All Branches"
   - `hasMultipleBranches`: Computed as `isAllBranchesSelected || selectedBranches.length > 1`

2. **BranchSelector Filter Component** with `filterBySelected={true}`:
   - Shows only currently selected branches in the dropdown
   - Reactively updates when navbar selection changes
   - Automatically syncs with BranchContext on component mount

3. **Auto-Refresh Pattern**:
   - When branch selection changes, data refreshes after 2 seconds
   - Calls `router.refresh()` and `loadBranches()` + `loadEntity()`
   - Allows UI to settle before fetching fresh data

#### **For Page Developers**
When creating new CRUD pages, implement this pattern:

```typescript
// 1. Import BranchContext and useRouter
import { useBranchContext } from '@/contexts/BranchContext';
import { useRouter } from 'next/navigation';

// 2. Initialize filter state with "All Branches" default
const [filterBranchId, setFilterBranchId] = useState<string>('__all__');

// 3. Sync filter with context on mount
useEffect(() => {
  if (isAllBranchesSelected || selectedBranches.length > 1) {
    setFilterBranchId('__all__');
  } else if (selectedBranches.length === 1) {
    setFilterBranchId(selectedBranches[0]);
  }
}, [isAllBranchesSelected, selectedBranches]);

// 4. Add auto-refresh on branch selection change
useEffect(() => {
  const timer = setTimeout(() => {
    router.refresh();
    loadBranches();
    loadEntities();
  }, 2000);
  return () => clearTimeout(timer);
}, [selectedBranches]);

// 5. Use filterBySelected={true} in filter dropdowns
<BranchSelector
  value={filterBranchId}
  onChange={(value) => setFilterBranchId(value)}
  filterBySelected={true}
  placeholder="Filter branches..."
/>

// 6. Conditionally show branch column/filter based on hasMultipleBranches
{hasMultipleBranches && (
  <div>
    {/* Branch filter dropdown */}
    {/* Branch table column */}
  </div>
)}
```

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
import { useRouter } from 'next/navigation';
import { useTranslations } from 'next-intl';
import { Plus, Search, RefreshCw, Pencil, Trash2, Package } from 'lucide-react';
import { toast } from 'sonner';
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
import { useBranchContext } from '@/contexts/BranchContext';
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
  
  // Routing
  const router = useRouter();
  
  // Branch Context
  const { isAllBranchesSelected, selectedBranches, hasMultipleBranches } = useBranchContext();
  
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
  const [filterBranchId, setFilterBranchId] = useState<string>('__all__');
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
  // Branch Context Synchronization
  // ========================================

  // Sync filter with branch context on mount
  useEffect(() => {
    if (isAllBranchesSelected || selectedBranches.length > 1) {
      setFilterBranchId('__all__');
    } else if (selectedBranches.length === 1) {
      setFilterBranchId(selectedBranches[0]);
    }
  }, [isAllBranchesSelected, selectedBranches]);

  // Auto-refresh on branch selection change
  useEffect(() => {
    const timer = setTimeout(() => {
      router.refresh();
      loadBranches();
      loadEntities();
    }, 2000);
    return () => clearTimeout(timer);
  }, [selectedBranches]);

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
      console.error('Failed to save entity:', error);
      toast.error(error?.error || t(editingEntity ? 'updateError' : 'createError'));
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
        toast.success(t('deleteSuccess'));
      } else {
        toast.error(result.error || t('deleteError'));
      }
    } catch (error: any) {
      console.error('Failed to delete entity:', error);
      toast.error(error?.error || t('deleteError'));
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

            {/* Branch Filter - Only visible when multiple branches or all branches selected */}
            {hasMultipleBranches && (
              <div>
                <BranchSelector
                  value={filterBranchId}
                  onChange={(value) => setFilterBranchId(value)}
                  filterBySelected={true}
                  placeholder={t('allBranches')}
                />
              </div>
            )}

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
                {hasMultipleBranches && <TableHead>{t('branch')}</TableHead>}
                <TableHead className="text-right">{t('actions')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {loading ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 5 : 4} className="text-center py-8">
                    {tCommon('loading')}
                  </TableCell>
                </TableRow>
              ) : entities.length === 0 ? (
                <TableRow>
                  <TableCell colSpan={hasMultipleBranches ? 5 : 4} className="text-center py-8 text-gray-500">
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
                    {hasMultipleBranches && <TableCell>{entity.branchName}</TableCell>}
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
                  filterBySelected={true}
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

### Branch Filtering Best Practices

Branch filtering is a core pattern across all CRUD pages. Implement these practices for consistency:

#### **Default Behavior**

✅ **DO:**
- Initialize `filterBranchId` state with `'__all__'` (All Branches default)
- Always include `useBranchContext()` to get `isAllBranchesSelected`, `selectedBranches`, `hasMultipleBranches`
- Sync filter on mount: if `isAllBranchesSelected || selectedBranches.length > 1` then set to `'__all__'`, else single branch
- Conditionally render branch column/filter based on `hasMultipleBranches`

❌ **DON'T:**
- Don't initialize filter to empty string `''`
- Don't show branch column when single branch is selected
- Don't forget the context sync effect on mount

#### **Dynamic Filter Dropdown**

✅ **DO:**
- Always use `filterBySelected={true}` on filter BranchSelector components
- Only use `filterBySelected={true}` on filter dropdowns (not form selectors)
- Form branch selectors should NOT have `filterBySelected` (show all available branches)
- BranchSelector reactively updates when context changes

❌ **DON'T:**
- Don't use `filterBySelected={true}` in create/edit forms
- Don't hardcode branch list - let BranchSelector manage it
- Don't forget to pass the value and onChange props

#### **Auto-Refresh Pattern**

✅ **DO:**
- Add 2-second debounce effect when `selectedBranches` changes
- Call `router.refresh()` to refresh Next.js data
- Call `loadBranches()` to update the branch list
- Call `loadEntity()` to refresh the data table
- Use `setTimeout` with cleanup to avoid multiple refreshes

❌ **DON'T:**
- Don't refresh immediately - use 2-second delay for UI to settle
- Don't forget `loadBranches()` - filter dropdown won't update without it
- Don't forget cleanup function to clear timeout on unmount

#### **TypeScript Typing**

✅ **DO:**
- Import `useBranchContext` from `@/contexts/BranchContext`
- Use destructuring: `const { isAllBranchesSelected, selectedBranches, hasMultipleBranches } = useBranchContext();`
- Type filter state as `string`: `const [filterBranchId, setFilterBranchId] = useState<string>('__all__');`

❌ **DON'T:**
- Don't assume context values without null checking
- Don't import BranchContext directly - use the hook
- Don't use other type for filterBranchId (always string)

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
- [ ] **Step 9**: Import `useBranchContext` from `@/contexts/BranchContext`
- [ ] **Step 10**: Import `useRouter` from `next/navigation`
- [ ] **Step 11**: Initialize `filterBranchId` state with `'__all__'` (All Branches default)
- [ ] **Step 12**: Add sync effect on mount to match filter with context selection
- [ ] **Step 13**: Add 2-second refresh effect on branch selection change
- [ ] **Step 14**: Use `filterBySelected={true}` on filter BranchSelector components
- [ ] **Step 15**: Conditionally show branch column/filter based on `hasMultipleBranches`
- [ ] **Step 16**: Implement data loading with pagination
- [ ] **Step 17**: Implement filters (search, branch, status)
- [ ] **Step 18**: Create form dialog for create/update
- [ ] **Step 19**: Add form validation with translated errors
- [ ] **Step 20**: Implement delete with confirmation
- [ ] **Step 21**: Add to navigation in `AppLayout.tsx`
- [ ] **Step 22**: Test with English and Arabic
- [ ] **Step 23**: Test CRUD operations (create, read, update, delete)
- [ ] **Step 24**: Test pagination and filtering
- [ ] **Step 25**: Test branch filtering with single/multiple/all branches
- [ ] **Step 26**: Test auto-refresh after branch selection change
- [ ] **Step 27**: Test RTL layout in Arabic mode
- [ ] **Step 28**: Build project and verify no TypeScript errors

---

## Additional Resources

### Setup Requirements

#### Toast Notifications Setup
1. **Install Sonner**:
   ```bash
   pnpm add sonner --filter @nanokids/tenant-app
   ```

2. **Create Toaster Component** (`src/components/ui/sonner.tsx`):
   ```typescript
   "use client"
   
   import { Toaster as Sonner } from "sonner"
   
   type ToasterProps = React.ComponentProps<typeof Sonner>
   
   const Toaster = ({ ...props }: ToasterProps) => {
     return (
       <Sonner
         className="toaster group"
         toastOptions={{
           classNames: {
             toast: "group toast group-[.toaster]:bg-white group-[.toaster]:text-gray-950 group-[.toaster]:border-gray-200 group-[.toaster]:shadow-lg",
             description: "group-[.toast]:text-gray-500",
             actionButton: "group-[.toast]:bg-gray-900 group-[.toast]:text-gray-50",
             cancelButton: "group-[.toast]:bg-gray-100 group-[.toast]:text-gray-500",
           },
         }}
         {...props}
       />
     )
   }
   
   export { Toaster }
   ```

3. **Add to Root Layout** (`src/app/layout.tsx`):
   ```typescript
   import { Toaster } from "@/components/ui/sonner";
   
   export default function RootLayout({ children }) {
     return (
       <html>
         <body>
           {children}
           <Toaster />
         </body>
       </html>
     );
   }
   ```

4. **Usage in Pages**:
   ```typescript
   import { toast } from 'sonner';
   
   // Success notification
   toast.success('Operation completed successfully');
   
   // Error notification
   toast.error('Something went wrong');
   
   // Info notification
   toast.info('Please wait...');
   ```

#### Delete Confirmation with AlertDialog
1. **Install Radix UI AlertDialog**:
   ```bash
   pnpm add @radix-ui/react-alert-dialog --filter @nanokids/tenant-app
   ```

2. **Create AlertDialog Component** (`src/components/ui/alert-dialog.tsx`):
   ```typescript
   "use client"
   
   import * as React from "react"
   import * as AlertDialogPrimitive from "@radix-ui/react-alert-dialog"
   import { cn } from "@/lib/utils"
   import { buttonVariants } from "@/components/ui/button"
   
   const AlertDialog = AlertDialogPrimitive.Root
   const AlertDialogTrigger = AlertDialogPrimitive.Trigger
   const AlertDialogPortal = AlertDialogPrimitive.Portal
   
   const AlertDialogOverlay = React.forwardRef<
     React.ElementRef<typeof AlertDialogPrimitive.Overlay>,
     React.ComponentPropsWithoutRef<typeof AlertDialogPrimitive.Overlay>
   >(({ className, ...props }, ref) => (
     <AlertDialogPrimitive.Overlay
       className={cn(
         "fixed inset-0 z-50 bg-black/80 data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0",
         className
       )}
       {...props}
       ref={ref}
     />
   ))
   AlertDialogOverlay.displayName = AlertDialogPrimitive.Overlay.displayName
   
   const AlertDialogContent = React.forwardRef<
     React.ElementRef<typeof AlertDialogPrimitive.Content>,
     React.ComponentPropsWithoutRef<typeof AlertDialogPrimitive.Content>
   >(({ className, ...props }, ref) => (
     <AlertDialogPortal>
       <AlertDialogOverlay />
       <AlertDialogPrimitive.Content
         ref={ref}
         className={cn(
           "fixed left-[50%] top-[50%] z-50 grid w-full max-w-lg translate-x-[-50%] translate-y-[-50%] gap-4 border bg-white p-6 shadow-lg duration-200 data-[state=open]:animate-in data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0 data-[state=closed]:zoom-out-95 data-[state=open]:zoom-in-95 data-[state=closed]:slide-out-to-left-1/2 data-[state=closed]:slide-out-to-top-[48%] data-[state=open]:slide-in-from-left-1/2 data-[state=open]:slide-in-from-top-[48%] sm:rounded-lg",
           className
         )}
         {...props}
       />
     </AlertDialogPortal>
   ))
   AlertDialogContent.displayName = AlertDialogPrimitive.Content.displayName
   
   const AlertDialogHeader = ({
     className,
     ...props
   }: React.HTMLAttributes<HTMLDivElement>) => (
     <div
       className={cn(
         "flex flex-col space-y-2 text-center sm:text-left",
         className
       )}
       {...props}
     />
   )
   AlertDialogHeader.displayName = "AlertDialogHeader"
   
   const AlertDialogFooter = ({
     className,
     ...props
   }: React.HTMLAttributes<HTMLDivElement>) => (
     <div
       className={cn(
         "flex flex-col-reverse sm:flex-row sm:justify-end sm:space-x-2",
         className
       )}
       {...props}
     />
   )
   AlertDialogFooter.displayName = "AlertDialogFooter"
   
   const AlertDialogTitle = React.forwardRef<
     React.ElementRef<typeof AlertDialogPrimitive.Title>,
     React.ComponentPropsWithoutRef<typeof AlertDialogPrimitive.Title>
   >(({ className, ...props }, ref) => (
     <AlertDialogPrimitive.Title
       ref={ref}
       className={cn("text-lg font-semibold", className)}
       {...props}
     />
   ))
   AlertDialogTitle.displayName = AlertDialogPrimitive.Title.displayName
   
   const AlertDialogDescription = React.forwardRef<
     React.ElementRef<typeof AlertDialogPrimitive.Description>,
     React.ComponentPropsWithoutRef<typeof AlertDialogPrimitive.Description>
   >(({ className, ...props }, ref) => (
     <AlertDialogPrimitive.Description
       ref={ref}
       className={cn("text-sm text-gray-500", className)}
       {...props}
     />
   ))
   AlertDialogDescription.displayName =
     AlertDialogPrimitive.Description.displayName
   
   const AlertDialogAction = React.forwardRef<
     React.ElementRef<typeof AlertDialogPrimitive.Action>,
     React.ComponentPropsWithoutRef<typeof AlertDialogPrimitive.Action>
   >(({ className, ...props }, ref) => (
     <AlertDialogPrimitive.Action
       ref={ref}
       className={cn(buttonVariants(), className)}
       {...props}
     />
   ))
   AlertDialogAction.displayName = AlertDialogPrimitive.Action.displayName
   
   const AlertDialogCancel = React.forwardRef<
     React.ElementRef<typeof AlertDialogPrimitive.Cancel>,
     React.ComponentPropsWithoutRef<typeof AlertDialogPrimitive.Cancel>
   >(({ className, ...props }, ref) => (
     <AlertDialogPrimitive.Cancel
       ref={ref}
       className={cn(
         buttonVariants({ variant: "outline" }),
         "mt-2 sm:mt-0",
         className
       )}
       {...props}
     />
   ))
   AlertDialogCancel.displayName = AlertDialogPrimitive.Cancel.displayName
   
   export {
     AlertDialog,
     AlertDialogPortal,
     AlertDialogOverlay,
     AlertDialogTrigger,
     AlertDialogContent,
     AlertDialogHeader,
     AlertDialogFooter,
     AlertDialogTitle,
     AlertDialogDescription,
     AlertDialogAction,
     AlertDialogCancel,
   }
   ```

3. **Add State Management for Delete Confirmation**:
   ```typescript
   // Add to component state (after form state)
   const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
   const [itemToDelete, setItemToDelete] = useState<YourEntityDto | null>(null);
   ```

4. **Update Delete Handler Pattern**:
   ```typescript
   // Replace browser confirm() with dialog
   const handleDeleteClick = (entity: YourEntityDto) => {
     setItemToDelete(entity);
     setDeleteDialogOpen(true);
   };
   
   const confirmDelete = async () => {
     if (!itemToDelete) return;
   
     try {
       const result = await apiClient.yourEntity.deleteYourEntity(itemToDelete.id);
       
       if (result.success) {
         await loadEntities();
         toast.success(t('deleteSuccess'));
       } else {
         toast.error(result.error || t('deleteError'));
       }
     } catch (error: any) {
       console.error('Failed to delete entity:', error);
       toast.error(error?.error || t('deleteError'));
     } finally {
       setDeleteDialogOpen(false);
       setItemToDelete(null);
     }
   };
   ```

5. **Update Delete Button in Table**:
   ```typescript
   <Button 
     variant="ghost" 
     size="sm" 
     onClick={() => handleDeleteClick(entity)}
   >
     <Trash2 className="h-4 w-4 text-red-600" />
   </Button>
   ```

6. **Add AlertDialog Component to JSX** (before closing div):
   ```typescript
   {/* Delete Confirmation Dialog */}
   <AlertDialog open={deleteDialogOpen} onOpenChange={setDeleteDialogOpen}>
     <AlertDialogContent>
       <AlertDialogHeader>
         <AlertDialogTitle>{t('deleteYourEntity')}</AlertDialogTitle>
         <AlertDialogDescription>
           {itemToDelete && t('deleteConfirm', { name: itemToDelete.name })}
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
   ```

7. **Import AlertDialog Components**:
   ```typescript
   import { AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription, AlertDialogFooter, AlertDialogHeader, AlertDialogTitle } from '@/components/ui/alert-dialog';
   ```

### shadcn/ui Components Used
- `Button` - Actions and form submissions
- `Card` - Content containers
- `Dialog` - Modal dialogs for create/edit
- `AlertDialog` - Confirmation dialogs for destructive actions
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
