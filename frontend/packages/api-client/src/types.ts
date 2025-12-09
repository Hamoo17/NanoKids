// ============================================================================
// Common Types
// ============================================================================

/**
 * Standard API response wrapper for all endpoints.
 */
export interface Result<T = void> {
  success: boolean;
  data?: T;
  error?: string;
  validationErrors?: string[];
}

/**
 * Paginated result wrapper for list endpoints.
 */
export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

// ============================================================================
// Enums
// ============================================================================

export enum TenantStatus {
  Active = 0,
  Suspended = 1,
  Cancelled = 2,
}

export type MasterRole = 'SuperAdmin' | 'CustomerServices';
export type TenantRole = 'TenantAdmin' | 'BranchManager' | 'Teacher' | 'Staff';

// ============================================================================
// Master Authentication Types
// ============================================================================

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  expiresAt: string;
  user: UserInfo;
}

export interface UserInfo {
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  roles: string[];
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface CreateMasterUserRequest {
  email: string;
  password: string;
  firstName: string | null;
  lastName: string | null;
  role: MasterRole;
}

export interface MasterUserResponse {
  id: string;
  email: string;
  firstName: string | null;
  lastName: string | null;
  isActive: boolean;
  createdAt: string;
  lastLoginAt: string | null;
  roles: string[];
}

// ============================================================================
// Tenant Management Types
// ============================================================================

export interface CreateTenantRequest {
  identifier: string;
  name: string;
  adminEmail: string;
  connectionString?: string;
  planId?: string;
  studentLimit?: number;
  branchLimit?: number;
}

export interface UpdateTenantRequest {
  name?: string;
  adminEmail?: string;
  status?: TenantStatus;
}

export interface TenantResponse {
  id: string;
  identifier: string;
  name: string | null;
  adminEmail: string | null;
  status: TenantStatus;
  createdAt: string;
  hasDatabase: boolean;
}

export interface TenantListItem {
  id: string;
  identifier: string;
  name: string | null;
  status: TenantStatus;
  createdAt: string;
}

export interface TenantStatsResponse {
  totalTenants: number;
  activeTenants: number;
  suspendedTenants: number;
  cancelledTenants: number;
}

// ============================================================================
// Tenant Authentication Types
// ============================================================================

export interface TenantLoginRequest {
  email: string;
  password: string;
}

export interface TenantLoginResponse {
  token: string;
  refreshToken: string;
  userId: string;
  email: string;
  fullName: string;
  roles: string[];
  branchId: string | null;
  tenantId: string;
  tenantName: string;
}

export interface RegisterTenantUserRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  roles: string[];
  branchId: string | null;
}

export interface ChangeTenantPasswordRequest {
  currentPassword: string;
  newPassword: string;
}

export interface TenantUserResponse {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  roles: string[];
  branchId: string | null;
  isActive: boolean;
  createdAt: string;
}

export interface TenantUsersPagedResponse {
  users: TenantUserResponse[];
  totalCount: number;
  page: number;
  pageSize: number;
}
