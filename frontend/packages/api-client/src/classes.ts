import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// Class DTOs
export interface ClassDto {
  id: string;
  name: string;
  description?: string;
  capacity: number;
  ageGroup: 'Infant' | 'Toddler' | 'PreSchool' | 'Kindergarten';
  isActive: boolean;
  branchId: string;
  branchName: string;
  levelId?: string;
  levelName?: string;
  teacherId?: string;
  teacherName?: string;
  studentCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateClassDto {
  name: string;
  description?: string;
  capacity: number;
  ageGroup: 'Infant' | 'Toddler' | 'PreSchool' | 'Kindergarten';
  branchId: string;
  levelId?: string;
  teacherId?: string;
  isActive?: boolean;
}

export interface UpdateClassDto {
  name: string;
  description?: string;
  capacity: number;
  ageGroup: 'Infant' | 'Toddler' | 'PreSchool' | 'Kindergarten';
  levelId?: string;
  teacherId?: string;
  isActive: boolean;
}

export interface GetClassesParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  teacherId?: string;
  isActive?: boolean;
  searchTerm?: string;
}

export class ClassService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  /**
   * Get paginated list of classes with optional filters.
   */
  async getClasses(params?: GetClassesParams): Promise<Result<PagedResult<ClassDto>>> {
    const queryParams = new URLSearchParams();
    
    if (params?.pageNumber) queryParams.append('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) queryParams.append('pageSize', params.pageSize.toString());
    if (params?.branchId) queryParams.append('branchId', params.branchId);
    if (params?.teacherId) queryParams.append('teacherId', params.teacherId);
    if (params?.isActive !== undefined) queryParams.append('isActive', params.isActive.toString());
    if (params?.searchTerm) queryParams.append('searchTerm', params.searchTerm);

    const query = queryParams.toString();
    const url = query ? `/api/classes?${query}` : '/api/classes';
    
    const { data } = await this.client.get<Result<PagedResult<ClassDto>>>(url);
    return data;
  }

  /**
   * Get a specific class by ID.
   */
  async getClassById(id: string): Promise<Result<ClassDto>> {
    const { data } = await this.client.get<Result<ClassDto>>(`/api/classes/${id}`);
    return data;
  }

  /**
   * Create a new class.
   */
  async createClass(data: CreateClassDto): Promise<Result<ClassDto>> {
    const { data: result } = await this.client.post<Result<ClassDto>>('/api/classes', data);
    return result;
  }

  /**
   * Update an existing class.
   */
  async updateClass(id: string, data: UpdateClassDto): Promise<Result<ClassDto>> {
    const { data: result } = await this.client.put<Result<ClassDto>>(`/api/classes/${id}`, data);
    return result;
  }

  /**
   * Delete a class (soft delete).
   */
  async deleteClass(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/classes/${id}`);
    return data;
  }
}
