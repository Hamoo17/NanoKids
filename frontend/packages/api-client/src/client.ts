import axios, { AxiosInstance, AxiosError, InternalAxiosRequestConfig } from 'axios';
import { Result } from './types';

export interface ApiClientConfig {
  baseURL: string;
  onUnauthorized?: () => void;
  getToken?: () => string | null;
  getRefreshToken?: () => string | null;
  setTokens?: (token: string, refreshToken: string) => void;
  getTenantId?: () => string | null;
  getBranchIds?: () => string | undefined;
  authType?: 'master' | 'tenant';
}

/**
 * Base API client with axios configuration, interceptors, and error handling.
 */
export class ApiClient {
  protected client: AxiosInstance;
  private config: ApiClientConfig;
  private isRefreshing = false;
  private refreshPromise: Promise<string | null> | null = null;

  constructor(config: ApiClientConfig) {
    this.config = config;

    this.client = axios.create({
      baseURL: config.baseURL,
      headers: {
        'Content-Type': 'application/json',
      },
      timeout: 30000,
    });

    this.setupInterceptors();
  }

  private setupInterceptors() {
    // Request interceptor - add auth token, tenant header, and branch header
    this.client.interceptors.request.use(
      (config: InternalAxiosRequestConfig) => {
        const token = this.config.getToken?.();
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
        }

        const tenantId = this.config.getTenantId?.();
        if (tenantId) {
          config.headers['X-Tenant'] = tenantId;
        }

        // Add X-Branch header for multi-branch filtering
        const branchIds = this.config.getBranchIds?.();
        console.log('[API Client] getBranchIds result:', branchIds);
        console.log('[API Client] Request URL:', config.url);
        if (branchIds) {
          config.headers['X-Branch'] = branchIds;
          console.log('[API Client] Added X-Branch header:', branchIds);
        } else {
          console.log('[API Client] No X-Branch header (All branches mode)');
        }

        return config;
      },
      (error) => Promise.reject(error)
    );

    // Response interceptor - handle errors and automatic token refresh
    this.client.interceptors.response.use(
      (response) => response,
      async (error: AxiosError<Result>) => {
        const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean };

        // Check if it's a 401 error and we haven't retried yet
        if (error.response?.status === 401 && !originalRequest._retry) {
          // Don't retry if it's a login or refresh endpoint
          const isAuthEndpoint = 
            originalRequest.url?.includes('/auth/login') ||
            originalRequest.url?.includes('/auth/refresh');

          if (!isAuthEndpoint && this.config.getRefreshToken && this.config.setTokens) {
            originalRequest._retry = true;

            try {
              const newToken = await this.refreshAccessToken();
              
              if (newToken && originalRequest.headers) {
                originalRequest.headers.Authorization = `Bearer ${newToken}`;
                return this.client(originalRequest);
              }
            } catch (refreshError) {
              // Refresh failed, call onUnauthorized to handle logout
              this.config.onUnauthorized?.();
              return Promise.reject(refreshError);
            }
          }
        }

        // Call onUnauthorized for any 401 that wasn't handled by refresh
        if (error.response?.status === 401) {
          this.config.onUnauthorized?.();
        }

        // Transform API errors to Result format if not already
        if (error.response?.data) {
          return Promise.reject(error.response.data);
        }

        // Network or other errors
        const fallbackError: Result = {
          success: false,
          error: error.message || 'An unexpected error occurred',
        };
        return Promise.reject(fallbackError);
      }
    );
  }

  private async refreshAccessToken(): Promise<string | null> {
    // If already refreshing, return the existing promise
    if (this.isRefreshing && this.refreshPromise) {
      return this.refreshPromise;
    }

    this.isRefreshing = true;
    
    this.refreshPromise = (async () => {
      try {
        const token = this.config.getToken?.();
        const refreshToken = this.config.getRefreshToken?.();

        if (!token || !refreshToken) {
          throw new Error('No tokens available');
        }

        // Determine the refresh endpoint based on auth type
        const refreshEndpoint = this.config.authType === 'tenant' 
          ? '/api/tenant/tenantauth/refresh'
          : '/api/master/auth/refresh';

        // Make refresh request without interceptors to avoid infinite loop
        const response = await axios.post<Result<{ token: string; refreshToken: string }>>(
          `${this.config.baseURL}${refreshEndpoint}`,
          { token, refreshToken },
          {
            headers: {
              'Content-Type': 'application/json',
              ...(this.config.getTenantId?.() && { 'X-Tenant': this.config.getTenantId!() })
            }
          }
        );

        if (response.data.success && response.data.data) {
          const { token: newToken, refreshToken: newRefreshToken } = response.data.data;
          
          // Update tokens using the provided setter
          this.config.setTokens?.(newToken, newRefreshToken);
          
          return newToken;
        }

        return null;
      } catch (error) {
        console.error('Token refresh failed:', error);
        return null;
      } finally {
        this.isRefreshing = false;
        this.refreshPromise = null;
      }
    })();

    return this.refreshPromise;
  }

  /**
   * Update the base URL (useful for switching between local/production)
   */
  setBaseURL(baseURL: string) {
    this.client.defaults.baseURL = baseURL;
  }

  /**
   * Update token getter function
   */
  setTokenGetter(getToken: () => string | null) {
    this.config.getToken = getToken;
  }

  /**
   * Update tenant ID getter function
   */
  setTenantIdGetter(getTenantId: () => string | null) {
    this.config.getTenantId = getTenantId;
  }
}
