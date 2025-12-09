// Export all types
export * from './types';

// Export base client
export { ApiClient } from './client';
export type { ApiClientConfig } from './client';

// Export services
export { MasterAuthService } from './masterAuth';
export { TenantService } from './tenants';
export { TenantAuthService } from './tenantAuth';
export { ClassService } from './classes';
export { BranchService } from './branches';
export type { ClassDto, CreateClassDto, UpdateClassDto, GetClassesParams } from './classes';
export type { BranchDto, GetBranchesParams, CreateBranchDto, UpdateBranchDto } from './branches';

// Export convenience factory
import { ApiClientConfig } from './client';
import { MasterAuthService } from './masterAuth';
import { TenantService } from './tenants';
import { TenantAuthService } from './tenantAuth';
import { ClassService } from './classes';
import { BranchService } from './branches';

/**
 * Main API client factory combining all services.
 */
export class NanoKidsApiClient {
  public masterAuth: MasterAuthService;
  public tenants: TenantService;
  public tenantAuth: TenantAuthService;
  public classes: ClassService;
  public branches: BranchService;

  constructor(config: ApiClientConfig) {
    this.masterAuth = new MasterAuthService(config);
    this.tenants = new TenantService(config);
    this.tenantAuth = new TenantAuthService(config);
    this.classes = new ClassService(config);
    this.branches = new BranchService(config);
  }

  /**
   * Update base URL for all services.
   */
  setBaseURL(baseURL: string) {
    this.masterAuth.setBaseURL(baseURL);
    this.tenants.setBaseURL(baseURL);
    this.tenantAuth.setBaseURL(baseURL);
    this.classes.setBaseURL(baseURL);
    this.branches.setBaseURL(baseURL);
  }

  /**
   * Update token getter for all services.
   */
  setTokenGetter(getToken: () => string | null) {
    this.masterAuth.setTokenGetter(getToken);
    this.tenants.setTokenGetter(getToken);
    this.tenantAuth.setTokenGetter(getToken);
    this.classes.setTokenGetter(getToken);
    this.branches.setTokenGetter(getToken);
  }

  /**
   * Update tenant ID getter for all services.
   */
  setTenantIdGetter(getTenantId: () => string | null) {
    this.masterAuth.setTenantIdGetter(getTenantId);
    this.tenants.setTenantIdGetter(getTenantId);
    this.tenantAuth.setTenantIdGetter(getTenantId);
    this.classes.setTenantIdGetter(getTenantId);
    this.branches.setTenantIdGetter(getTenantId);
  }
}

/**
 * Create a new NanoKids API client with default configuration.
 * 
 * @param config - Partial configuration for the API client
 * @param config.baseURL - Backend API base URL. If not provided, uses NEXT_PUBLIC_API_URL or defaults to localhost
 * @param config.getToken - Function to retrieve authentication token
 * @param config.getTenantId - Function to retrieve tenant ID (for X-Tenant header)
 * @param tenantId - Static tenant ID (alternative to getTenantId function)
 */
export function createApiClient(
  config?: Partial<ApiClientConfig> & { tenantId?: string }
): NanoKidsApiClient {
  const defaultConfig: ApiClientConfig = {
    baseURL: config?.baseURL || process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5072',
    getToken: config?.getToken,
    getTenantId: config?.getTenantId || (config?.tenantId ? () => config.tenantId || null : undefined),
    onUnauthorized: config?.onUnauthorized,
  };

  return new NanoKidsApiClient(defaultConfig);
}
