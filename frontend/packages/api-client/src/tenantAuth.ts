import { ApiClient } from './client';
import {
  Result,
  TenantLoginRequest,
  TenantLoginResponse,
  TenantUserResponse,
  RegisterTenantUserRequest,
  ChangeTenantPasswordRequest,
  TenantUsersPagedResponse,
} from './types';

/**
 * Tenant authentication API service.
 * Handles login and user management within a specific tenant context.
 * Requires X-Tenant header to be set.
 */
export class TenantAuthService extends ApiClient {
  /**
   * Login as a tenant user.
   * Requires X-Tenant header.
   */
  async login(request: TenantLoginRequest): Promise<Result<TenantLoginResponse>> {
    const { data } = await this.client.post<Result<TenantLoginResponse>>(
      '/api/tenant/tenantauth/login',
      request
    );
    return data;
  }

  /**
   * Refresh access token using refresh token.
   * Requires X-Tenant header.
   */
  async refreshToken(token: string, refreshToken: string): Promise<Result<TenantLoginResponse>> {
    const { data } = await this.client.post<Result<TenantLoginResponse>>(
      '/api/tenant/tenantauth/refresh',
      { token, refreshToken }
    );
    return data;
  }

  /**
   * Get current authenticated tenant user info.
   */
  async getCurrentUser(): Promise<Result<TenantUserResponse>> {
    const { data } = await this.client.get<Result<TenantUserResponse>>(
      '/api/tenant/tenantauth/me'
    );
    return data;
  }

  /**
   * Get all tenant users (paginated).
   * Requires TenantAdmin role.
   */
  async getUsers(page: number = 1, pageSize: number = 20): Promise<Result<TenantUsersPagedResponse>> {
    const { data } = await this.client.get<Result<TenantUsersPagedResponse>>(
      '/api/tenant/tenantauth/users',
      {
        params: { page, pageSize },
      }
    );
    return data;
  }

  /**
   * Register a new tenant user.
   * Requires TenantAdmin role.
   */
  async registerUser(request: RegisterTenantUserRequest): Promise<Result<TenantUserResponse>> {
    const { data } = await this.client.post<Result<TenantUserResponse>>(
      '/api/tenant/tenantauth/users',
      request
    );
    return data;
  }

  /**
   * Change user password.
   * Users can change their own password, or TenantAdmin can change any password.
   */
  async changePassword(
    userId: string,
    request: ChangeTenantPasswordRequest
  ): Promise<Result<string>> {
    const { data } = await this.client.post<Result<string>>(
      `/api/tenant/tenantauth/users/${userId}/change-password`,
      request
    );
    return data;
  }

  /**
   * Activate a tenant user.
   * Requires TenantAdmin role.
   */
  async activateUser(userId: string): Promise<Result<string>> {
    const { data } = await this.client.post<Result<string>>(
      `/api/tenant/tenantauth/users/${userId}/activate`
    );
    return data;
  }

  /**
   * Deactivate a tenant user.
   * Requires TenantAdmin role.
   */
  async deactivateUser(userId: string): Promise<Result<string>> {
    const { data } = await this.client.post<Result<string>>(
      `/api/tenant/tenantauth/users/${userId}/deactivate`
    );
    return data;
  }
}
