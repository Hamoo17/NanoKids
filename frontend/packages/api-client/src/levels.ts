import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ========================================
// DTOs (Data Transfer Objects)
// ========================================

export interface LevelDto {
  id: string;
  name: string;
  branchId: string;
  branchName: string;
  classCount: number;
  studentCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateLevelDto {
  name: string;
  branchId: string;
}

export interface UpdateLevelDto {
  name: string;
}

export interface GetLevelsParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  searchTerm?: string;
}

// ========================================
// Level Service
// ========================================

export class LevelService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  async getLevels(params: GetLevelsParams = {}): Promise<Result<PagedResult<LevelDto>>> {
    const { data } = await this.client.get<Result<PagedResult<LevelDto>>>('/api/levels', { params });
    return data;
  }

  async getLevelById(id: string): Promise<Result<LevelDto>> {
    const { data } = await this.client.get<Result<LevelDto>>(`/api/levels/${id}`);
    return data;
  }

  async createLevel(dto: CreateLevelDto): Promise<Result<LevelDto>> {
    const { data } = await this.client.post<Result<LevelDto>>('/api/levels', dto);
    return data;
  }

  async updateLevel(id: string, dto: UpdateLevelDto): Promise<Result<LevelDto>> {
    const { data } = await this.client.put<Result<LevelDto>>(`/api/levels/${id}`, dto);
    return data;
  }

  async deleteLevel(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/levels/${id}`);
    return data;
  }
}
