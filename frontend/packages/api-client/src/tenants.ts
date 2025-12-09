import { ApiClient } from './client';
import {
  Result,
  CreateTenantRequest,
  UpdateTenantRequest,
  TenantResponse,
  TenantListItem,
  TenantStatsResponse,
} from './types';

/**
 * Tenant management API service.
 * Handles CRUD operations for tenant lifecycle (SuperAdmin only).
 */
export class TenantService extends ApiClient {
  /**
   * Get all tenants.
   */
  async getAllTenants(): Promise<Result<TenantListItem[]>> {
    const { data } = await this.client.get<Result<TenantListItem[]>>('/api/tenants');
    return data;
  }

  /**
   * Get tenant by ID.
   */
  async getTenantById(id: string): Promise<Result<TenantResponse>> {
    const { data } = await this.client.get<Result<TenantResponse>>(`/api/tenants/${id}`);
    return data;
  }

  /**
   * Get tenant by identifier (subdomain).
   */
  async getTenantByIdentifier(identifier: string): Promise<Result<TenantResponse>> {
    const { data } = await this.client.get<Result<TenantResponse>>(
      `/api/tenants/by-identifier/${identifier}`
    );
    return data;
  }

  /**
   * Get tenant statistics for dashboard.
   */
  async getTenantStats(): Promise<Result<TenantStatsResponse>> {
    const { data } = await this.client.get<Result<TenantStatsResponse>>('/api/tenants/stats');
    return data;
  }

  /**
   * Create a new tenant with database provisioning.
   */
  async createTenant(request: CreateTenantRequest): Promise<Result<TenantResponse>> {
    const { data } = await this.client.post<Result<TenantResponse>>('/api/tenants', request);
    return data;
  }

  /**
   * Update tenant details.
   */
  async updateTenant(id: string, request: UpdateTenantRequest): Promise<Result<TenantResponse>> {
    const { data } = await this.client.put<Result<TenantResponse>>(
      `/api/tenants/${id}`,
      request
    );
    return data;
  }

  /**
   * Activate a tenant.
   */
  async activateTenant(id: string): Promise<Result> {
    const { data } = await this.client.post<Result>(`/api/tenants/${id}/activate`);
    return data;
  }

  /**
   * Suspend a tenant.
   */
  async suspendTenant(id: string): Promise<Result> {
    const { data } = await this.client.post<Result>(`/api/tenants/${id}/suspend`);
    return data;
  }

  /**
   * Cancel tenant subscription (data retained for grace period).
   */
  async cancelTenant(id: string): Promise<Result> {
    const { data } = await this.client.post<Result>(`/api/tenants/${id}/cancel`);
    return data;
  }

  /**
   * Permanently delete tenant and database.
   * CAUTION: This action is irreversible!
   */
  async deleteTenant(id: string): Promise<Result> {
    const { data } = await this.client.delete<Result>(`/api/tenants/${id}`, {
      params: { confirmDelete: true },
    });
    return data;
  }

  /**
   * Manually provision tenant database.
   */
  async provisionTenantDatabase(id: string): Promise<Result> {
    const { data } = await this.client.post<Result>(`/api/tenants/${id}/provision`);
    return data;
  }
}
