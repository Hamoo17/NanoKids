import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ========================================
// DTOs (Data Transfer Objects)
// ========================================

/**
 * Staff read DTO - matches backend StaffDto
 */
export interface StaffDto {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  phone?: string;
  hireDate?: string;
  baseSalary: number;
  deviceUserID?: string;
  isActive: boolean;
  workStartTime?: string;
  workEndTime?: string;
  gracePeriod: number;
  show_salary: boolean;
  show_attend: boolean;
  show_Leave: boolean;
  work_days: number;
  roleID?: string;
  roleName?: string;
  userId?: string;
  branchId: string;
  branchName: string;
  classCount: number;
  createdAt: string;
  updatedAt: string;
}

/**
 * Create DTO - for POST requests
 */
export interface CreateStaffDto {
  firstName: string;
  lastName: string;
  phone?: string;
  hireDate?: string;
  baseSalary: number;
  deviceUserID?: string;
  isActive?: boolean;
  workStartTime?: string;
  workEndTime?: string;
  gracePeriod?: number;
  show_salary?: boolean;
  show_attend?: boolean;
  show_Leave?: boolean;
  work_days?: number;
  roleID?: string;
  branchId: string;
}

/**
 * Update DTO - for PUT requests
 */
export interface UpdateStaffDto {
  firstName: string;
  lastName: string;
  phone?: string;
  hireDate?: string;
  baseSalary: number;
  deviceUserID?: string;
  isActive: boolean;
  workStartTime?: string;
  workEndTime?: string;
  gracePeriod: number;
  show_salary: boolean;
  show_attend: boolean;
  show_Leave: boolean;
  work_days: number;
  roleID?: string;
}

/**
 * Query parameters for list endpoint
 */
export interface GetStaffParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  roleID?: string;
  isActive?: boolean;
  searchTerm?: string;
}

/**
 * Service for Staff CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
export class StaffService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  // ========================================
  // READ Operations
  // ========================================

  /**
   * Get paginated list of staff with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getStaff(params?: GetStaffParams): Promise<Result<PagedResult<StaffDto>>> {
    const queryParams = new URLSearchParams();
    
    if (params?.pageNumber) queryParams.append('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());
    if (params?.branchId) queryParams.append('branchId', params.branchId);
    if (params?.roleID) queryParams.append('roleID', params.roleID);
    if (params?.isActive !== undefined) queryParams.append('isActive', params.isActive.toString());
    if (params?.searchTerm) queryParams.append('searchTerm', params.searchTerm);

    const query = queryParams.toString();
    const url = query ? `/api/staff?${query}` : '/api/staff';
    
    const { data } = await this.client.get<Result<PagedResult<StaffDto>>>(url);
    return data;
  }

  /**
   * Get a specific staff member by ID.
   * @param id Staff ID (Guid)
   * @returns Single staff member wrapped in Result<T>
   */
  async getStaffById(id: string): Promise<Result<StaffDto>> {
    const { data } = await this.client.get<Result<StaffDto>>(`/api/staff/${id}`);
    return data;
  }

  // ========================================
  // CREATE Operation
  // ========================================

  /**
   * Create a new staff member.
   * @param dto Create data transfer object
   * @returns Created staff member wrapped in Result<T>
   */
  async createStaff(dto: CreateStaffDto): Promise<Result<StaffDto>> {
    const { data } = await this.client.post<Result<StaffDto>>('/api/staff', dto);
    return data;
  }

  // ========================================
  // UPDATE Operation
  // ========================================

  /**
   * Update an existing staff member.
   * @param id Staff ID to update
   * @param dto Update data transfer object
   * @returns Updated staff member wrapped in Result<T>
   */
  async updateStaff(id: string, dto: UpdateStaffDto): Promise<Result<StaffDto>> {
    const { data} = await this.client.put<Result<StaffDto>>(`/api/staff/${id}`, dto);
    return data;
  }

  // ========================================
  // DELETE Operation
  // ========================================

  /**
   * Delete a staff member (soft delete).
   * @param id Staff ID to delete
   * @returns Success result
   */
  async deleteStaff(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/staff/${id}`);
    return data;
  }
}
