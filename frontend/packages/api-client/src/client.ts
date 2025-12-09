import axios, { AxiosInstance, AxiosError, InternalAxiosRequestConfig } from 'axios';
import { Result } from './types';

export interface ApiClientConfig {
  baseURL: string;
  onUnauthorized?: () => void;
  getToken?: () => string | null;
  getTenantId?: () => string | null;
}

/**
 * Base API client with axios configuration, interceptors, and error handling.
 */
export class ApiClient {
  protected client: AxiosInstance;
  private config: ApiClientConfig;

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
    // Request interceptor - add auth token and tenant header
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

        return config;
      },
      (error) => Promise.reject(error)
    );

    // Response interceptor - handle errors globally
    this.client.interceptors.response.use(
      (response) => response,
      (error: AxiosError<Result>) => {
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
