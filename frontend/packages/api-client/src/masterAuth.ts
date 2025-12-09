import { ApiClient } from './client';
import {
  Result,
  LoginRequest,
  LoginResponse,
  UserInfo,
  ChangePasswordRequest,
  CreateMasterUserRequest,
  MasterUserResponse,
} from './types';

/**
 * Master authentication API service.
 * Handles login, user management for SuperAdmin and CustomerServices.
 */
export class MasterAuthService extends ApiClient {
  /**
   * Login as master user (SuperAdmin/CustomerServices).
   */
  async login(request: LoginRequest): Promise<Result<LoginResponse>> {
    const { data } = await this.client.post<Result<LoginResponse>>(
      '/api/master/auth/login',
      request
    );
    return data;
  }

  /**
   * Refresh access token using refresh token.
   */
  async refreshToken(token: string, refreshToken: string): Promise<Result<LoginResponse>> {
    const { data } = await this.client.post<Result<LoginResponse>>(
      '/api/master/auth/refresh',
      { token, refreshToken }
    );
    return data;
  }

  /**
   * Get current authenticated master user info.
   */
  async getCurrentUser(): Promise<Result<UserInfo>> {
    const { data } = await this.client.get<Result<UserInfo>>('/api/master/auth/me');
    return data;
  }

  /**
   * Change current user's password.
   */
  async changePassword(request: ChangePasswordRequest): Promise<Result> {
    const { data } = await this.client.post<Result>(
      '/api/master/auth/change-password',
      request
    );
    return data;
  }

  /**
   * Get all master users (SuperAdmin only).
   */
  async getAllUsers(): Promise<Result<MasterUserResponse[]>> {
    const { data } = await this.client.get<Result<MasterUserResponse[]>>(
      '/api/master/auth/users'
    );
    return data;
  }

  /**
   * Create a new master user (SuperAdmin only).
   */
  async createUser(request: CreateMasterUserRequest): Promise<Result<MasterUserResponse>> {
    const { data } = await this.client.post<Result<MasterUserResponse>>(
      '/api/master/auth/users',
      request
    );
    return data;
  }

  /**
   * Activate a master user (SuperAdmin only).
   */
  async activateUser(userId: string): Promise<Result> {
    const { data } = await this.client.post<Result>(
      `/api/master/auth/users/${userId}/activate`
    );
    return data;
  }

  /**
   * Deactivate a master user (SuperAdmin only).
   */
  async deactivateUser(userId: string): Promise<Result> {
    const { data } = await this.client.post<Result>(
      `/api/master/auth/users/${userId}/deactivate`
    );
    return data;
  }
}
