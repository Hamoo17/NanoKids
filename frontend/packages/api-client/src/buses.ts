import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ========================================
// DTOs (Data Transfer Objects)
// ========================================

/**
 * Bus read DTO - matches backend BusDto
 */
export interface BusDto {
  id: string;
  busName: string;
  driverId?: string;
  driverName?: string;
  branchId: string;
  branchName: string;
  createdAt: string;
  updatedAt: string;
}

/**
 * Create DTO - for POST requests
 */
export interface CreateBusDto {
  busName: string;
  branchId: string;
  driverId?: string;
}

/**
 * Update DTO - for PUT requests
 */
export interface UpdateBusDto {
  busName: string;
  driverId?: string;
}

/**
 * Query parameters for list endpoint
 */
export interface GetBusesParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  searchTerm?: string;
}

// ========================================
// Service
// ========================================

/**
 * Service for Bus CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
export class BusService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  /**
   * Get paginated list of buses with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getBuses(params?: GetBusesParams): Promise<Result<PagedResult<BusDto>>> {
    const queryParams = new URLSearchParams();
    
    if (params?.pageNumber) queryParams.append('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());
    if (params?.branchId) queryParams.append('branchId', params.branchId);
    if (params?.searchTerm) queryParams.append('searchTerm', params.searchTerm);

    const query = queryParams.toString();
    const url = query ? `/api/buses?${query}` : '/api/buses';
    
    const { data } = await this.client.get<Result<PagedResult<BusDto>>>(url);
    return data;
  }

  /**
   * Get a specific bus by ID.
   * @param id Bus ID (Guid)
   * @returns Single bus wrapped in Result<T>
   */
  async getBusById(id: string): Promise<Result<BusDto>> {
    const { data } = await this.client.get<Result<BusDto>>(`/api/buses/${id}`);
    return data;
  }

  /**
   * Create a new bus.
   * @param dto Create data transfer object
   * @returns Created bus wrapped in Result<T>
   */
  async createBus(dto: CreateBusDto): Promise<Result<BusDto>> {
    const { data } = await this.client.post<Result<BusDto>>('/api/buses', dto);
    return data;
  }

  /**
   * Update an existing bus.
   * @param id Bus ID to update
   * @param dto Update data transfer object
   * @returns Updated bus wrapped in Result<T>
   */
  async updateBus(id: string, dto: UpdateBusDto): Promise<Result<BusDto>> {
    const { data } = await this.client.put<Result<BusDto>>(`/api/buses/${id}`, dto);
    return data;
  }

  /**
   * Delete a bus (soft delete).
   * @param id Bus ID to delete
   * @returns Success result
   */
  async deleteBus(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/buses/${id}`);
    return data;
  }
}
