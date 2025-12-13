import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ========================================
// DTOs (Data Transfer Objects)
// ========================================

/**
 * Role read DTO - matches backend RoleDto
 */
export interface RoleDto {
  id: string;
  roleName: string;
  branchId: string;
  branchName: string;
  staffCount: number;
  createdAt: string;
  updatedAt: string;
}

/**
 * Create DTO - for POST requests
 */
export interface CreateRoleDto {
  roleName: string;
  branchId: string;
}

/**
 * Update DTO - for PUT requests
 */
export interface UpdateRoleDto {
  roleName: string;
}

/**
 * Query parameters for list endpoint
 */
export interface GetRolesParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  searchTerm?: string;
}

/**
 * Service for Role CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
export class RoleService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  // ========================================
  // READ Operations
  // ========================================

  /**
   * Get paginated list of roles with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getRoles(params?: GetRolesParams): Promise<Result<PagedResult<RoleDto>>> {
    const queryParams = new URLSearchParams();
    
    if (params?.pageNumber) queryParams.append('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());
    if (params?.branchId) queryParams.append('branchId', params.branchId);
    if (params?.searchTerm) queryParams.append('searchTerm', params.searchTerm);

    const query = queryParams.toString();
    const url = query ? `/api/roles?${query}` : '/api/roles';
    
    const { data } = await this.client.get<Result<PagedResult<RoleDto>>>(url);
    return data;
  }

  /**
   * Get a specific role by ID.
   * @param id Role ID (Guid)
   * @returns Single role wrapped in Result<T>
   */
  async getRoleById(id: string): Promise<Result<RoleDto>> {
    const { data } = await this.client.get<Result<RoleDto>>(`/api/roles/${id}`);
    return data;
  }

  // ========================================
  // CREATE Operation
  // ========================================

  /**
   * Create a new role.
   * @param dto Create data transfer object
   * @returns Created role wrapped in Result<T>
   */
  async createRole(dto: CreateRoleDto): Promise<Result<RoleDto>> {
    const { data } = await this.client.post<Result<RoleDto>>('/api/roles', dto);
    return data;
  }

  // ========================================
  // UPDATE Operation
  // ========================================

  /**
   * Update an existing role.
   * @param id Role ID to update
   * @param dto Update data transfer object
   * @returns Updated role wrapped in Result<T>
   */
  async updateRole(id: string, dto: UpdateRoleDto): Promise<Result<RoleDto>> {
    const { data } = await this.client.put<Result<RoleDto>>(`/api/roles/${id}`, dto);
    return data;
  }

  // ========================================
  // DELETE Operation
  // ========================================

  /**
   * Delete a role (soft delete).
   * @param id Role ID to delete
   * @returns Success result
   */
  async deleteRole(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/roles/${id}`);
    return data;
  }
}
