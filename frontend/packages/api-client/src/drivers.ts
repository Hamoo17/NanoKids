import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ========================================
// DTOs (Data Transfer Objects)
// ========================================

/**
 * Driver read DTO - matches backend DriverDto
 */
export interface DriverDto {
  id: string;
  driverName: string;
  phone?: string;
  address?: string;
  idNumber?: string;
  branchId: string;
  branchName: string;
  assignedBusesCount: number;
  createdAt: string;
  updatedAt: string;
}

/**
 * Create DTO - for POST requests
 */
export interface CreateDriverDto {
  driverName: string;
  phone?: string;
  address?: string;
  idNumber?: string;
  branchId: string;
}

/**
 * Update DTO - for PUT requests
 */
export interface UpdateDriverDto {
  driverName: string;
  phone?: string;
  address?: string;
  idNumber?: string;
}

/**
 * Query parameters for list endpoint
 */
export interface GetDriversParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  searchTerm?: string;
}

// ========================================
// Service
// ========================================

/**
 * Service for Driver CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
export class DriverService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  /**
   * Get paginated list of drivers with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getDrivers(params?: GetDriversParams): Promise<Result<PagedResult<DriverDto>>> {
    const queryParams = new URLSearchParams();
    
    if (params?.pageNumber) queryParams.append('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());
    if (params?.branchId) queryParams.append('branchId', params.branchId);
    if (params?.searchTerm) queryParams.append('searchTerm', params.searchTerm);

    const query = queryParams.toString();
    const url = query ? `/api/drivers?${query}` : '/api/drivers';
    
    const { data } = await this.client.get<Result<PagedResult<DriverDto>>>(url);
    return data;
  }

  /**
   * Get a specific driver by ID.
   * @param id Driver ID (Guid)
   * @returns Single driver wrapped in Result<T>
   */
  async getDriverById(id: string): Promise<Result<DriverDto>> {
    const { data } = await this.client.get<Result<DriverDto>>(`/api/drivers/${id}`);
    return data;
  }

  /**
   * Create a new driver.
   * @param dto Create data transfer object
   * @returns Created driver wrapped in Result<T>
   */
  async createDriver(dto: CreateDriverDto): Promise<Result<DriverDto>> {
    const { data } = await this.client.post<Result<DriverDto>>('/api/drivers', dto);
    return data;
  }

  /**
   * Update an existing driver.
   * @param id Driver ID to update
   * @param dto Update data transfer object
   * @returns Updated driver wrapped in Result<T>
   */
  async updateDriver(id: string, dto: UpdateDriverDto): Promise<Result<DriverDto>> {
    const { data } = await this.client.put<Result<DriverDto>>(`/api/drivers/${id}`, dto);
    return data;
  }

  /**
   * Delete a driver (soft delete).
   * @param id Driver ID to delete
   * @returns Success result
   */
  async deleteDriver(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/drivers/${id}`);
    return data;
  }
}
