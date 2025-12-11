import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ===== DTOs =====

export interface ParentDto {
  id: string;
  fatherName: string;
  fatherPhone?: string;
  fatherEmail?: string;
  motherName?: string;
  motherPhone?: string;
  address?: string;
  parentStatus: string;
  branchId: string;
  branchName: string;
  studentCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateParentDto {
  fatherName: string;
  fatherPhone?: string;
  fatherEmail?: string;
  motherName?: string;
  motherPhone?: string;
  address?: string;
  branchId: string;
}

export interface UpdateParentDto {
  fatherName: string;
  fatherPhone?: string;
  fatherEmail?: string;
  motherName?: string;
  motherPhone?: string;
  address?: string;
  parentStatus: string;
}

export interface GetParentsParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  parentStatus?: string;
  searchTerm?: string;
}

// ===== Service =====

export class ParentService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  async getParents(params?: GetParentsParams): Promise<Result<PagedResult<ParentDto>>> {
    const { data } = await this.client.get<Result<PagedResult<ParentDto>>>('/api/parents', { params });
    return data;
  }

  async getParentById(id: string): Promise<Result<ParentDto>> {
    const { data } = await this.client.get<Result<ParentDto>>(`/api/parents/${id}`);
    return data;
  }

  async createParent(dto: CreateParentDto): Promise<Result<ParentDto>> {
    const { data } = await this.client.post<Result<ParentDto>>('/api/parents', dto);
    return data;
  }

  async updateParent(id: string, dto: UpdateParentDto): Promise<Result<ParentDto>> {
    const { data } = await this.client.put<Result<ParentDto>>(`/api/parents/${id}`, dto);
    return data;
  }

  async deleteParent(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/parents/${id}`);
    return data;
  }
}
