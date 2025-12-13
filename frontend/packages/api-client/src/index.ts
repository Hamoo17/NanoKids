// Export all types
export * from './types';

// Export base client
export { ApiClient } from './client';
export type { ApiClientConfig } from './client';

// Type guard for browser environment - check if we have access to browser APIs
const isBrowser = (() => {
  try {
    return typeof localStorage !== 'undefined';
  } catch {
    return false;
  }
})();

// Export services
export { MasterAuthService } from './masterAuth';
export { TenantService } from './tenants';
export { TenantAuthService } from './tenantAuth';
export { ClassService } from './classes';
export { BranchService } from './branches';
export { BusService } from './buses';
export { DriverService } from './drivers';
export { LevelService } from './levels';
export { ParentService } from './parents';
export { StudentService } from './students';
export { RoleService } from './roles';
export { StaffService } from './staff';
export { StudentDailyTrackingService } from './student-daily-tracking';
export { StudentAttendanceService } from './student-attendance';
export type { ClassDto, CreateClassDto, UpdateClassDto, GetClassesParams } from './classes';
export type { BranchDto, GetBranchesParams, CreateBranchDto, UpdateBranchDto } from './branches';
export type { BusDto, CreateBusDto, UpdateBusDto, GetBusesParams } from './buses';
export type { DriverDto, CreateDriverDto, UpdateDriverDto, GetDriversParams } from './drivers';
export type { LevelDto, CreateLevelDto, UpdateLevelDto, GetLevelsParams } from './levels';
export type { ParentDto, CreateParentDto, UpdateParentDto, GetParentsParams } from './parents';
export type { StudentDto, CreateStudentDto, UpdateStudentDto, GetStudentsParams } from './students';
export type { RoleDto, CreateRoleDto, UpdateRoleDto, GetRolesParams } from './roles';
export type { StaffDto, CreateStaffDto, UpdateStaffDto, GetStaffParams } from './staff';
export type { StudentDailyTrackingDto, CreateStudentDailyTrackingDto, UpdateStudentDailyTrackingDto, GetStudentDailyTrackingParams } from './student-daily-tracking';
export type { StudentAttendanceDto, CreateStudentAttendanceDto, UpdateStudentAttendanceDto, GetStudentAttendanceParams, BulkAttendanceDto, StudentAttendanceEntry } from './student-attendance';

// Export convenience factory
import { ApiClientConfig } from './client';
import { MasterAuthService } from './masterAuth';
import { TenantService } from './tenants';
import { TenantAuthService } from './tenantAuth';
import { ClassService } from './classes';
import { BranchService } from './branches';
import { BusService } from './buses';
import { DriverService } from './drivers';
import { LevelService } from './levels';
import { ParentService } from './parents';
import { StudentService } from './students';
import { RoleService } from './roles';
import { StaffService } from './staff';
import { StudentDailyTrackingService } from './student-daily-tracking';
import { StudentAttendanceService } from './student-attendance';

/**
 * Main API client factory combining all services.
 */
export class NanoKidsApiClient {
  public masterAuth: MasterAuthService;
  public tenants: TenantService;
  public tenantAuth: TenantAuthService;
  public classes: ClassService;
  public branches: BranchService;
  public buses: BusService;
  public drivers: DriverService;
  public levels: LevelService;
  public parents: ParentService;
  public students: StudentService;
  public roles: RoleService;
  public staff: StaffService;
  public studentDailyTracking: StudentDailyTrackingService;
  public studentAttendance: StudentAttendanceService;

  constructor(config: ApiClientConfig) {
    this.masterAuth = new MasterAuthService(config);
    this.tenants = new TenantService(config);
    this.tenantAuth = new TenantAuthService(config);
    this.classes = new ClassService(config);
    this.branches = new BranchService(config);
    this.buses = new BusService(config);
    this.drivers = new DriverService(config);
    this.levels = new LevelService(config);
    this.parents = new ParentService(config);
    this.students = new StudentService(config);
    this.roles = new RoleService(config);
    this.staff = new StaffService(config);
    this.studentDailyTracking = new StudentDailyTrackingService(config);
    this.studentAttendance = new StudentAttendanceService(config);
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
    this.buses.setBaseURL(baseURL);
    this.drivers.setBaseURL(baseURL);
    this.levels.setBaseURL(baseURL);
    this.parents.setBaseURL(baseURL);
    this.students.setBaseURL(baseURL);
    this.roles.setBaseURL(baseURL);
    this.staff.setBaseURL(baseURL);
    this.studentDailyTracking.setBaseURL(baseURL);
    this.studentAttendance.setBaseURL(baseURL);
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
    this.buses.setTokenGetter(getToken);
    this.drivers.setTokenGetter(getToken);
    this.levels.setTokenGetter(getToken);
    this.parents.setTokenGetter(getToken);
    this.students.setTokenGetter(getToken);
    this.roles.setTokenGetter(getToken);
    this.staff.setTokenGetter(getToken);
    this.studentDailyTracking.setTokenGetter(getToken);
    this.studentAttendance.setTokenGetter(getToken);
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
    this.buses.setTenantIdGetter(getTenantId);
    this.drivers.setTenantIdGetter(getTenantId);
    this.levels.setTenantIdGetter(getTenantId);
    this.parents.setTenantIdGetter(getTenantId);
    this.students.setTenantIdGetter(getTenantId);
    this.roles.setTenantIdGetter(getTenantId);
    this.staff.setTenantIdGetter(getTenantId);
    this.studentAttendance.setTenantIdGetter(getTenantId);
    this.studentDailyTracking.setTenantIdGetter(getTenantId);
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
    getRefreshToken: config?.getRefreshToken,
    setTokens: config?.setTokens,
    getTenantId: config?.getTenantId || (config?.tenantId ? () => config.tenantId || null : undefined),
    getBranchIds: config?.getBranchIds,
    onUnauthorized: config?.onUnauthorized,
    authType: config?.authType,
  };

  return new NanoKidsApiClient(defaultConfig);
}

/**
 * Create API client for master console with automatic token refresh.
 * Automatically retrieves and refreshes tokens from localStorage.
 * 
 * @param baseURL - Backend API base URL
 * @param onLogout - Callback when user needs to re-authenticate
 */
export function createMasterApiClient(
  baseURL?: string,
  onLogout?: () => void
): NanoKidsApiClient {
  return createApiClient({
    baseURL: baseURL || process.env.NEXT_PUBLIC_API_URL,
    authType: 'master',
    getToken: () => {
      if (isBrowser) {
        return localStorage.getItem('token');
      }
      return null;
    },
    getRefreshToken: () => {
      if (isBrowser) {
        return localStorage.getItem('refreshToken');
      }
      return null;
    },
    setTokens: (token: string, refreshToken: string) => {
      if (isBrowser) {
        localStorage.setItem('token', token);
        localStorage.setItem('refreshToken', refreshToken);
      }
    },
    onUnauthorized: () => {
      if (isBrowser) {
        localStorage.removeItem('token');
        localStorage.removeItem('refreshToken');
        localStorage.removeItem('user');
      }
      onLogout?.();
    }
  });
}

/**
 * Create API client for tenant app with automatic token refresh.
 * Automatically retrieves and refreshes tokens from localStorage.
 * 
 * @param baseURL - Backend API base URL
 * @param tenantId - Tenant identifier for X-Tenant header
 * @param onLogout - Callback when user needs to re-authenticate
 */
export function createTenantApiClient(
  baseURL?: string,
  tenantId?: string,
  onLogout?: () => void
): NanoKidsApiClient {
  return createApiClient({
    baseURL: baseURL || process.env.NEXT_PUBLIC_API_URL,
    authType: 'tenant',
    tenantId: tenantId || (isBrowser ? localStorage.getItem('tenantId') : null) || undefined,
    getToken: () => {
      if (isBrowser) {
        return localStorage.getItem('tenant_token');
      }
      return null;
    },
    getRefreshToken: () => {
      if (isBrowser) {
        return localStorage.getItem('tenant_refreshToken');
      }
      return null;
    },
    setTokens: (token: string, refreshToken: string) => {
      if (isBrowser) {
        localStorage.setItem('tenant_token', token);
        localStorage.setItem('tenant_refreshToken', refreshToken);
      }
    },
    onUnauthorized: () => {
      if (isBrowser) {
        localStorage.removeItem('tenant_token');
        localStorage.removeItem('tenant_refreshToken');
        localStorage.removeItem('tenant_user');
        localStorage.removeItem('tenantId');
      }
      onLogout?.();
    }
  });
}
