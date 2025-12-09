import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

export interface BranchDto {
  id: string;
  name: string;
  address?: string;
  phone?: string;
  email?: string;
  isActive: boolean;
  createdAt: string;
}

export interface GetBranchesParams {
  pageNumber?: number;
  pageSize?: number;
  isActive?: boolean;
  searchTerm?: string;
}

export class BranchService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  /**
   * Get paginated list of branches with filters
   */
  async getBranches(params?: GetBranchesParams): Promise<Result<PagedResult<BranchDto>>> {
    const { data } = await this.client.get<Result<PagedResult<BranchDto>>>('/api/branches', { params });
    return data;
  }

  /**
   * Get branches accessible to the current user
   * Returns all active branches for Tenant Admin, or user's assigned branch for others
   */
  async getMyBranches(): Promise<Result<BranchDto[]>> {
    const { data } = await this.client.get<Result<BranchDto[]>>('/api/branches/my-branches');
    return data;
  }

  /**
   * Get branch by ID
   */
  async getBranchById(id: string): Promise<Result<BranchDto>> {
    const { data } = await this.client.get<Result<BranchDto>>(`/api/branches/${id}`);
    return data;
  }

  /**
   * Create a new branch
   */
  async createBranch(dto: CreateBranchDto): Promise<Result<BranchDto>> {
    const { data } = await this.client.post<Result<BranchDto>>('/api/branches', dto);
    return data;
  }

  /**
   * Update an existing branch
   */
  async updateBranch(id: string, dto: UpdateBranchDto): Promise<Result<BranchDto>> {
    const { data } = await this.client.put<Result<BranchDto>>(`/api/branches/${id}`, dto);
    return data;
  }

  /**
   * Delete a branch
   */
  async deleteBranch(id: string): Promise<Result<boolean>> {
    const { data } = await this.client.delete<Result<boolean>>(`/api/branches/${id}`);
    return data;
  }
}

export interface CreateBranchDto {
  name: string;
  address?: string;
  phone?: string;
  email?: string;
  isActive?: boolean;
}

export interface UpdateBranchDto {
  name: string;
  address?: string;
  phone?: string;
  email?: string;
  isActive: boolean;
}
