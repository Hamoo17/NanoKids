import { AxiosInstance } from 'axios';

/**
 * Standard API response wrapper for all endpoints.
 */
interface Result<T = void> {
    success: boolean;
    data?: T;
    error?: string;
    validationErrors?: string[];
}
/**
 * Paginated result wrapper for list endpoints.
 */
interface PagedResult<T> {
    items: T[];
    pageNumber: number;
    pageSize: number;
    totalCount: number;
    totalPages: number;
    hasPreviousPage: boolean;
    hasNextPage: boolean;
}
declare enum TenantStatus {
    Active = 0,
    Suspended = 1,
    Cancelled = 2
}
type MasterRole = 'SuperAdmin' | 'CustomerServices';
type TenantRole = 'TenantAdmin' | 'BranchManager' | 'Teacher' | 'Staff';
interface LoginRequest {
    email: string;
    password: string;
}
interface LoginResponse {
    token: string;
    refreshToken: string;
    expiresAt: string;
    user: UserInfo;
}
interface UserInfo {
    id: string;
    email: string;
    firstName: string | null;
    lastName: string | null;
    roles: string[];
}
interface ChangePasswordRequest {
    currentPassword: string;
    newPassword: string;
}
interface CreateMasterUserRequest {
    email: string;
    password: string;
    firstName: string | null;
    lastName: string | null;
    role: MasterRole;
}
interface MasterUserResponse {
    id: string;
    email: string;
    firstName: string | null;
    lastName: string | null;
    isActive: boolean;
    createdAt: string;
    lastLoginAt: string | null;
    roles: string[];
}
interface CreateTenantRequest {
    identifier: string;
    name: string;
    adminEmail: string;
    connectionString?: string;
    planId?: string;
    studentLimit?: number;
    branchLimit?: number;
}
interface UpdateTenantRequest {
    name?: string;
    adminEmail?: string;
    status?: TenantStatus;
}
interface TenantResponse {
    id: string;
    identifier: string;
    name: string | null;
    adminEmail: string | null;
    status: TenantStatus;
    createdAt: string;
    hasDatabase: boolean;
}
interface TenantListItem {
    id: string;
    identifier: string;
    name: string | null;
    status: TenantStatus;
    createdAt: string;
}
interface TenantStatsResponse {
    totalTenants: number;
    activeTenants: number;
    suspendedTenants: number;
    cancelledTenants: number;
}
interface TenantLoginRequest {
    email: string;
    password: string;
}
interface TenantLoginResponse {
    token: string;
    refreshToken: string;
    userId: string;
    email: string;
    fullName: string;
    roles: string[];
    branchId: string | null;
    tenantId: string;
    tenantName: string;
}
interface RegisterTenantUserRequest {
    email: string;
    password: string;
    firstName: string;
    lastName: string;
    roles: string[];
    branchId: string | null;
}
interface ChangeTenantPasswordRequest {
    currentPassword: string;
    newPassword: string;
}
interface TenantUserResponse {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
    fullName: string;
    roles: string[];
    branchId: string | null;
    isActive: boolean;
    createdAt: string;
}
interface TenantUsersPagedResponse {
    users: TenantUserResponse[];
    totalCount: number;
    page: number;
    pageSize: number;
}

interface ApiClientConfig {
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
declare class ApiClient {
    protected client: AxiosInstance;
    private config;
    private isRefreshing;
    private refreshPromise;
    constructor(config: ApiClientConfig);
    private setupInterceptors;
    private refreshAccessToken;
    /**
     * Update the base URL (useful for switching between local/production)
     */
    setBaseURL(baseURL: string): void;
    /**
     * Update token getter function
     */
    setTokenGetter(getToken: () => string | null): void;
    /**
     * Update tenant ID getter function
     */
    setTenantIdGetter(getTenantId: () => string | null): void;
}

/**
 * Master authentication API service.
 * Handles login, user management for SuperAdmin and CustomerServices.
 */
declare class MasterAuthService extends ApiClient {
    /**
     * Login as master user (SuperAdmin/CustomerServices).
     */
    login(request: LoginRequest): Promise<Result<LoginResponse>>;
    /**
     * Refresh access token using refresh token.
     */
    refreshToken(token: string, refreshToken: string): Promise<Result<LoginResponse>>;
    /**
     * Get current authenticated master user info.
     */
    getCurrentUser(): Promise<Result<UserInfo>>;
    /**
     * Change current user's password.
     */
    changePassword(request: ChangePasswordRequest): Promise<Result>;
    /**
     * Get all master users (SuperAdmin only).
     */
    getAllUsers(): Promise<Result<MasterUserResponse[]>>;
    /**
     * Create a new master user (SuperAdmin only).
     */
    createUser(request: CreateMasterUserRequest): Promise<Result<MasterUserResponse>>;
    /**
     * Activate a master user (SuperAdmin only).
     */
    activateUser(userId: string): Promise<Result>;
    /**
     * Deactivate a master user (SuperAdmin only).
     */
    deactivateUser(userId: string): Promise<Result>;
}

/**
 * Tenant management API service.
 * Handles CRUD operations for tenant lifecycle (SuperAdmin only).
 */
declare class TenantService extends ApiClient {
    /**
     * Get all tenants.
     */
    getAllTenants(): Promise<Result<TenantListItem[]>>;
    /**
     * Get tenant by ID.
     */
    getTenantById(id: string): Promise<Result<TenantResponse>>;
    /**
     * Get tenant by identifier (subdomain).
     */
    getTenantByIdentifier(identifier: string): Promise<Result<TenantResponse>>;
    /**
     * Get tenant statistics for dashboard.
     */
    getTenantStats(): Promise<Result<TenantStatsResponse>>;
    /**
     * Create a new tenant with database provisioning.
     */
    createTenant(request: CreateTenantRequest): Promise<Result<TenantResponse>>;
    /**
     * Update tenant details.
     */
    updateTenant(id: string, request: UpdateTenantRequest): Promise<Result<TenantResponse>>;
    /**
     * Activate a tenant.
     */
    activateTenant(id: string): Promise<Result>;
    /**
     * Suspend a tenant.
     */
    suspendTenant(id: string): Promise<Result>;
    /**
     * Cancel tenant subscription (data retained for grace period).
     */
    cancelTenant(id: string): Promise<Result>;
    /**
     * Permanently delete tenant and database.
     * CAUTION: This action is irreversible!
     */
    deleteTenant(id: string): Promise<Result>;
    /**
     * Manually provision tenant database.
     */
    provisionTenantDatabase(id: string): Promise<Result>;
}

/**
 * Tenant authentication API service.
 * Handles login and user management within a specific tenant context.
 * Requires X-Tenant header to be set.
 */
declare class TenantAuthService extends ApiClient {
    /**
     * Login as a tenant user.
     * Requires X-Tenant header.
     */
    login(request: TenantLoginRequest): Promise<Result<TenantLoginResponse>>;
    /**
     * Refresh access token using refresh token.
     * Requires X-Tenant header.
     */
    refreshToken(token: string, refreshToken: string): Promise<Result<TenantLoginResponse>>;
    /**
     * Get current authenticated tenant user info.
     */
    getCurrentUser(): Promise<Result<TenantUserResponse>>;
    /**
     * Get all tenant users (paginated).
     * Requires TenantAdmin role.
     */
    getUsers(page?: number, pageSize?: number): Promise<Result<TenantUsersPagedResponse>>;
    /**
     * Register a new tenant user.
     * Requires TenantAdmin role.
     */
    registerUser(request: RegisterTenantUserRequest): Promise<Result<TenantUserResponse>>;
    /**
     * Change user password.
     * Users can change their own password, or TenantAdmin can change any password.
     */
    changePassword(userId: string, request: ChangeTenantPasswordRequest): Promise<Result<string>>;
    /**
     * Activate a tenant user.
     * Requires TenantAdmin role.
     */
    activateUser(userId: string): Promise<Result<string>>;
    /**
     * Deactivate a tenant user.
     * Requires TenantAdmin role.
     */
    deactivateUser(userId: string): Promise<Result<string>>;
}

interface ClassDto {
    id: string;
    name: string;
    description?: string;
    capacity: number;
    ageGroup: 'Infant' | 'Toddler' | 'PreSchool' | 'Kindergarten';
    isActive: boolean;
    branchId: string;
    branchName: string;
    levelId?: string;
    levelName?: string;
    teacherId?: string;
    teacherName?: string;
    studentCount: number;
    createdAt: string;
    updatedAt: string;
}
interface CreateClassDto {
    name: string;
    description?: string;
    capacity: number;
    ageGroup: 'Infant' | 'Toddler' | 'PreSchool' | 'Kindergarten';
    branchId: string;
    levelId?: string;
    teacherId?: string;
    isActive?: boolean;
}
interface UpdateClassDto {
    name: string;
    description?: string;
    capacity: number;
    ageGroup: 'Infant' | 'Toddler' | 'PreSchool' | 'Kindergarten';
    levelId?: string;
    teacherId?: string;
    isActive: boolean;
}
interface GetClassesParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    teacherId?: string;
    isActive?: boolean;
    searchTerm?: string;
}
declare class ClassService extends ApiClient {
    constructor(config: ApiClientConfig);
    /**
     * Get paginated list of classes with optional filters.
     */
    getClasses(params?: GetClassesParams): Promise<Result<PagedResult<ClassDto>>>;
    /**
     * Get a specific class by ID.
     */
    getClassById(id: string): Promise<Result<ClassDto>>;
    /**
     * Create a new class.
     */
    createClass(data: CreateClassDto): Promise<Result<ClassDto>>;
    /**
     * Update an existing class.
     */
    updateClass(id: string, data: UpdateClassDto): Promise<Result<ClassDto>>;
    /**
     * Delete a class (soft delete).
     */
    deleteClass(id: string): Promise<Result<void>>;
}

interface BranchDto {
    id: string;
    name: string;
    address?: string;
    phone?: string;
    email?: string;
    isActive: boolean;
    createdAt: string;
}
interface GetBranchesParams {
    pageNumber?: number;
    pageSize?: number;
    isActive?: boolean;
    searchTerm?: string;
}
declare class BranchService extends ApiClient {
    constructor(config: ApiClientConfig);
    /**
     * Get paginated list of branches with filters
     */
    getBranches(params?: GetBranchesParams): Promise<Result<PagedResult<BranchDto>>>;
    /**
     * Get branches accessible to the current user
     * Returns all active branches for Tenant Admin, or user's assigned branch for others
     */
    getMyBranches(): Promise<Result<BranchDto[]>>;
    /**
     * Get branch by ID
     */
    getBranchById(id: string): Promise<Result<BranchDto>>;
    /**
     * Create a new branch
     */
    createBranch(dto: CreateBranchDto): Promise<Result<BranchDto>>;
    /**
     * Update an existing branch
     */
    updateBranch(id: string, dto: UpdateBranchDto): Promise<Result<BranchDto>>;
    /**
     * Delete a branch
     */
    deleteBranch(id: string): Promise<Result<boolean>>;
}
interface CreateBranchDto {
    name: string;
    address?: string;
    phone?: string;
    email?: string;
    isActive?: boolean;
}
interface UpdateBranchDto {
    name: string;
    address?: string;
    phone?: string;
    email?: string;
    isActive: boolean;
}

/**
 * Bus read DTO - matches backend BusDto
 */
interface BusDto {
    id: string;
    busName: string;
    driverId?: string;
    driverName?: string;
    branchId: string;
    branchName: string;
    createdAt: string;
    updatedAt: string;
}
/**
 * Create DTO - for POST requests
 */
interface CreateBusDto {
    busName: string;
    branchId: string;
    driverId?: string;
}
/**
 * Update DTO - for PUT requests
 */
interface UpdateBusDto {
    busName: string;
    driverId?: string;
}
/**
 * Query parameters for list endpoint
 */
interface GetBusesParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    searchTerm?: string;
}
/**
 * Service for Bus CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
declare class BusService extends ApiClient {
    constructor(config: ApiClientConfig);
    /**
     * Get paginated list of buses with optional filters.
     * @param params Query parameters for filtering and pagination
     * @returns Paginated result wrapped in Result<T>
     */
    getBuses(params?: GetBusesParams): Promise<Result<PagedResult<BusDto>>>;
    /**
     * Get a specific bus by ID.
     * @param id Bus ID (Guid)
     * @returns Single bus wrapped in Result<T>
     */
    getBusById(id: string): Promise<Result<BusDto>>;
    /**
     * Create a new bus.
     * @param dto Create data transfer object
     * @returns Created bus wrapped in Result<T>
     */
    createBus(dto: CreateBusDto): Promise<Result<BusDto>>;
    /**
     * Update an existing bus.
     * @param id Bus ID to update
     * @param dto Update data transfer object
     * @returns Updated bus wrapped in Result<T>
     */
    updateBus(id: string, dto: UpdateBusDto): Promise<Result<BusDto>>;
    /**
     * Delete a bus (soft delete).
     * @param id Bus ID to delete
     * @returns Success result
     */
    deleteBus(id: string): Promise<Result<void>>;
}

/**
 * Driver read DTO - matches backend DriverDto
 */
interface DriverDto {
    id: string;
    driverName: string;
    phone?: string;
    address?: string;
    idNumber?: string;
    branchId: string;
    branchName: string;
    assignedBusesCount: number;
    createdAt: string;
    updatedAt: string;
}
/**
 * Create DTO - for POST requests
 */
interface CreateDriverDto {
    driverName: string;
    phone?: string;
    address?: string;
    idNumber?: string;
    branchId: string;
}
/**
 * Update DTO - for PUT requests
 */
interface UpdateDriverDto {
    driverName: string;
    phone?: string;
    address?: string;
    idNumber?: string;
}
/**
 * Query parameters for list endpoint
 */
interface GetDriversParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    searchTerm?: string;
}
/**
 * Service for Driver CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
declare class DriverService extends ApiClient {
    constructor(config: ApiClientConfig);
    /**
     * Get paginated list of drivers with optional filters.
     * @param params Query parameters for filtering and pagination
     * @returns Paginated result wrapped in Result<T>
     */
    getDrivers(params?: GetDriversParams): Promise<Result<PagedResult<DriverDto>>>;
    /**
     * Get a specific driver by ID.
     * @param id Driver ID (Guid)
     * @returns Single driver wrapped in Result<T>
     */
    getDriverById(id: string): Promise<Result<DriverDto>>;
    /**
     * Create a new driver.
     * @param dto Create data transfer object
     * @returns Created driver wrapped in Result<T>
     */
    createDriver(dto: CreateDriverDto): Promise<Result<DriverDto>>;
    /**
     * Update an existing driver.
     * @param id Driver ID to update
     * @param dto Update data transfer object
     * @returns Updated driver wrapped in Result<T>
     */
    updateDriver(id: string, dto: UpdateDriverDto): Promise<Result<DriverDto>>;
    /**
     * Delete a driver (soft delete).
     * @param id Driver ID to delete
     * @returns Success result
     */
    deleteDriver(id: string): Promise<Result<void>>;
}

interface LevelDto {
    id: string;
    name: string;
    branchId: string;
    branchName: string;
    classCount: number;
    studentCount: number;
    createdAt: string;
    updatedAt: string;
}
interface CreateLevelDto {
    name: string;
    branchId: string;
}
interface UpdateLevelDto {
    name: string;
}
interface GetLevelsParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    searchTerm?: string;
}
declare class LevelService extends ApiClient {
    constructor(config: ApiClientConfig);
    getLevels(params?: GetLevelsParams): Promise<Result<PagedResult<LevelDto>>>;
    getLevelById(id: string): Promise<Result<LevelDto>>;
    createLevel(dto: CreateLevelDto): Promise<Result<LevelDto>>;
    updateLevel(id: string, dto: UpdateLevelDto): Promise<Result<LevelDto>>;
    deleteLevel(id: string): Promise<Result<void>>;
}

interface ParentDto {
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
interface CreateParentDto {
    fatherName: string;
    fatherPhone?: string;
    fatherEmail?: string;
    motherName?: string;
    motherPhone?: string;
    address?: string;
    branchId: string;
}
interface UpdateParentDto {
    fatherName: string;
    fatherPhone?: string;
    fatherEmail?: string;
    motherName?: string;
    motherPhone?: string;
    address?: string;
    parentStatus: string;
}
interface GetParentsParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    parentStatus?: string;
    searchTerm?: string;
}
declare class ParentService extends ApiClient {
    constructor(config: ApiClientConfig);
    getParents(params?: GetParentsParams): Promise<Result<PagedResult<ParentDto>>>;
    getParentById(id: string): Promise<Result<ParentDto>>;
    createParent(dto: CreateParentDto): Promise<Result<ParentDto>>;
    updateParent(id: string, dto: UpdateParentDto): Promise<Result<ParentDto>>;
    deleteParent(id: string): Promise<Result<void>>;
}

interface StudentDto {
    id: string;
    firstName: string;
    lastName: string;
    fullName: string;
    dateOfBirth: string;
    gender: string;
    isActive: boolean;
    enrollmentDate?: string;
    withdrawalDate?: string;
    period?: string;
    address?: string;
    branchId: string;
    branchName: string;
    parentId?: string;
    parentName?: string;
    levelId?: string;
    levelName?: string;
    classId?: string;
    className?: string;
    busId?: string;
    busNumber?: string;
    createdAt: string;
    updatedAt: string;
}
interface CreateStudentDto {
    firstName: string;
    lastName: string;
    dateOfBirth: string;
    gender: string;
    isActive?: boolean;
    enrollmentDate?: string;
    period?: string;
    address?: string;
    branchId: string;
    parentId?: string;
    levelId?: string;
    classId?: string;
    busId?: string;
}
interface UpdateStudentDto {
    firstName: string;
    lastName: string;
    dateOfBirth: string;
    gender: string;
    isActive: boolean;
    enrollmentDate?: string;
    withdrawalDate?: string;
    period?: string;
    address?: string;
    parentId?: string;
    levelId?: string;
    classId?: string;
    busId?: string;
}
interface GetStudentsParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    classId?: string;
    levelId?: string;
    parentId?: string;
    gender?: string;
    isActive?: boolean;
    searchTerm?: string;
}
declare class StudentService extends ApiClient {
    constructor(config: ApiClientConfig);
    getStudents(params?: GetStudentsParams): Promise<Result<PagedResult<StudentDto>>>;
    getStudentById(id: string): Promise<Result<StudentDto>>;
    createStudent(dto: CreateStudentDto): Promise<Result<StudentDto>>;
    updateStudent(id: string, dto: UpdateStudentDto): Promise<Result<StudentDto>>;
    deleteStudent(id: string): Promise<Result<void>>;
}

/**
 * Role read DTO - matches backend RoleDto
 */
interface RoleDto {
    id: string;
    roleName: string;
    branchId: string;
    branchName: string;
    staffCount: number;
    createdAt: string;
    updatedAt: string;
}
/**
 * Create DTO - for POST requests
 */
interface CreateRoleDto {
    roleName: string;
    branchId: string;
}
/**
 * Update DTO - for PUT requests
 */
interface UpdateRoleDto {
    roleName: string;
}
/**
 * Query parameters for list endpoint
 */
interface GetRolesParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    searchTerm?: string;
}
/**
 * Service for Role CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
declare class RoleService extends ApiClient {
    constructor(config: ApiClientConfig);
    /**
     * Get paginated list of roles with optional filters.
     * @param params Query parameters for filtering and pagination
     * @returns Paginated result wrapped in Result<T>
     */
    getRoles(params?: GetRolesParams): Promise<Result<PagedResult<RoleDto>>>;
    /**
     * Get a specific role by ID.
     * @param id Role ID (Guid)
     * @returns Single role wrapped in Result<T>
     */
    getRoleById(id: string): Promise<Result<RoleDto>>;
    /**
     * Create a new role.
     * @param dto Create data transfer object
     * @returns Created role wrapped in Result<T>
     */
    createRole(dto: CreateRoleDto): Promise<Result<RoleDto>>;
    /**
     * Update an existing role.
     * @param id Role ID to update
     * @param dto Update data transfer object
     * @returns Updated role wrapped in Result<T>
     */
    updateRole(id: string, dto: UpdateRoleDto): Promise<Result<RoleDto>>;
    /**
     * Delete a role (soft delete).
     * @param id Role ID to delete
     * @returns Success result
     */
    deleteRole(id: string): Promise<Result<void>>;
}

/**
 * Staff read DTO - matches backend StaffDto
 */
interface StaffDto {
    id: string;
    firstName: string;
    lastName: string;
    fullName: string;
    phone?: string;
    hireDate?: string;
    baseSalary: number;
    deviceUserID?: string;
    isActive: boolean;
    workStartTime?: string;
    workEndTime?: string;
    gracePeriod: number;
    show_salary: boolean;
    show_attend: boolean;
    show_Leave: boolean;
    work_days: number;
    roleID?: string;
    roleName?: string;
    userId?: string;
    branchId: string;
    branchName: string;
    classCount: number;
    createdAt: string;
    updatedAt: string;
}
/**
 * Create DTO - for POST requests
 */
interface CreateStaffDto {
    firstName: string;
    lastName: string;
    phone?: string;
    hireDate?: string;
    baseSalary: number;
    deviceUserID?: string;
    isActive?: boolean;
    workStartTime?: string;
    workEndTime?: string;
    gracePeriod?: number;
    show_salary?: boolean;
    show_attend?: boolean;
    show_Leave?: boolean;
    work_days?: number;
    roleID?: string;
    branchId: string;
}
/**
 * Update DTO - for PUT requests
 */
interface UpdateStaffDto {
    firstName: string;
    lastName: string;
    phone?: string;
    hireDate?: string;
    baseSalary: number;
    deviceUserID?: string;
    isActive: boolean;
    workStartTime?: string;
    workEndTime?: string;
    gracePeriod: number;
    show_salary: boolean;
    show_attend: boolean;
    show_Leave: boolean;
    work_days: number;
    roleID?: string;
}
/**
 * Query parameters for list endpoint
 */
interface GetStaffParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    roleID?: string;
    isActive?: boolean;
    searchTerm?: string;
}
/**
 * Service for Staff CRUD operations.
 * Extends ApiClient to inherit axios configuration and interceptors.
 */
declare class StaffService extends ApiClient {
    constructor(config: ApiClientConfig);
    /**
     * Get paginated list of staff with optional filters.
     * @param params Query parameters for filtering and pagination
     * @returns Paginated result wrapped in Result<T>
     */
    getStaff(params?: GetStaffParams): Promise<Result<PagedResult<StaffDto>>>;
    /**
     * Get a specific staff member by ID.
     * @param id Staff ID (Guid)
     * @returns Single staff member wrapped in Result<T>
     */
    getStaffById(id: string): Promise<Result<StaffDto>>;
    /**
     * Create a new staff member.
     * @param dto Create data transfer object
     * @returns Created staff member wrapped in Result<T>
     */
    createStaff(dto: CreateStaffDto): Promise<Result<StaffDto>>;
    /**
     * Update an existing staff member.
     * @param id Staff ID to update
     * @param dto Update data transfer object
     * @returns Updated staff member wrapped in Result<T>
     */
    updateStaff(id: string, dto: UpdateStaffDto): Promise<Result<StaffDto>>;
    /**
     * Delete a staff member (soft delete).
     * @param id Staff ID to delete
     * @returns Success result
     */
    deleteStaff(id: string): Promise<Result<void>>;
}

interface StudentDailyTrackingDto {
    id: string;
    studentId: string;
    studentName: string;
    trackingDate: string;
    attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
    checkInTime?: string;
    checkOutTime?: string;
    meals?: string;
    medicine?: string;
    activities?: string;
    toiletVisits?: string;
    mood?: string;
    behavior?: string;
    waterTakenCount: number;
    napTime?: string;
    notes?: string;
    branchId: string;
    branchName: string;
    createdAt: string;
    updatedAt: string;
}
interface CreateStudentDailyTrackingDto {
    studentId: string;
    trackingDate: string;
    attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
    checkInTime?: string;
    checkOutTime?: string;
    meals?: string;
    medicine?: string;
    activities?: string;
    toiletVisits?: string;
    mood?: string;
    behavior?: string;
    waterTakenCount: number;
    napTime?: string;
    notes?: string;
    branchId: string;
}
interface UpdateStudentDailyTrackingDto {
    attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
    checkInTime?: string;
    checkOutTime?: string;
    meals?: string;
    medicine?: string;
    activities?: string;
    toiletVisits?: string;
    mood?: string;
    behavior?: string;
    waterTakenCount: number;
    napTime?: string;
    notes?: string;
}
interface GetStudentDailyTrackingParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    studentId?: string;
    trackingDate?: string;
    searchTerm?: string;
}
declare class StudentDailyTrackingService extends ApiClient {
    constructor(config: ApiClientConfig);
    getStudentDailyTrackings(params: GetStudentDailyTrackingParams): Promise<Result<PagedResult<StudentDailyTrackingDto>>>;
    getStudentDailyTrackingById(id: string): Promise<Result<StudentDailyTrackingDto>>;
    createStudentDailyTracking(dto: CreateStudentDailyTrackingDto): Promise<Result<StudentDailyTrackingDto>>;
    updateStudentDailyTracking(id: string, dto: UpdateStudentDailyTrackingDto): Promise<Result<StudentDailyTrackingDto>>;
    deleteStudentDailyTracking(id: string): Promise<Result<null>>;
}

interface StudentAttendanceDto {
    id: string;
    studentId: string;
    studentName: string;
    branchId: string;
    branchName: string;
    date: string;
    checkInTime: string | null;
    checkOutTime: string | null;
    attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
    reason: string | null;
    classId: string | null;
    className: string | null;
    levelId: string | null;
    levelName: string | null;
    createdAt: string;
    updatedAt: string;
}
interface CreateStudentAttendanceDto {
    studentId: string;
    date: string;
    checkInTime?: string | null;
    checkOutTime?: string | null;
    attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
    reason?: string | null;
    branchId: string;
}
interface UpdateStudentAttendanceDto {
    checkInTime?: string | null;
    checkOutTime?: string | null;
    attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
    reason?: string | null;
}
interface BulkAttendanceDto {
    date: string;
    branchId: string;
    classId?: string | null;
    levelId?: string | null;
    entries: StudentAttendanceEntry[];
}
interface StudentAttendanceEntry {
    studentId: string;
    attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
    checkInTime?: string | null;
    checkOutTime?: string | null;
    reason?: string | null;
}
interface GetStudentAttendanceParams {
    pageNumber?: number;
    pageSize?: number;
    branchId?: string;
    studentId?: string;
    classId?: string;
    levelId?: string;
    date?: string;
    fromDate?: string;
    toDate?: string;
    status?: 'Present' | 'Absent' | 'Late' | 'Excused';
    searchTerm?: string;
}
declare class StudentAttendanceService extends ApiClient {
    constructor(config: ApiClientConfig);
    getStudentAttendances(params: GetStudentAttendanceParams): Promise<Result<PagedResult<StudentAttendanceDto>>>;
    getStudentAttendanceById(id: string): Promise<Result<StudentAttendanceDto>>;
    createStudentAttendance(dto: CreateStudentAttendanceDto): Promise<Result<StudentAttendanceDto>>;
    updateStudentAttendance(id: string, dto: UpdateStudentAttendanceDto): Promise<Result<StudentAttendanceDto>>;
    deleteStudentAttendance(id: string): Promise<Result<void>>;
    bulkCreateAttendance(dto: BulkAttendanceDto): Promise<Result<StudentAttendanceDto[]>>;
}

/**
 * Main API client factory combining all services.
 */
declare class NanoKidsApiClient {
    masterAuth: MasterAuthService;
    tenants: TenantService;
    tenantAuth: TenantAuthService;
    classes: ClassService;
    branches: BranchService;
    buses: BusService;
    drivers: DriverService;
    levels: LevelService;
    parents: ParentService;
    students: StudentService;
    roles: RoleService;
    staff: StaffService;
    studentDailyTracking: StudentDailyTrackingService;
    studentAttendance: StudentAttendanceService;
    constructor(config: ApiClientConfig);
    /**
     * Update base URL for all services.
     */
    setBaseURL(baseURL: string): void;
    /**
     * Update token getter for all services.
     */
    setTokenGetter(getToken: () => string | null): void;
    /**
     * Update tenant ID getter for all services.
     */
    setTenantIdGetter(getTenantId: () => string | null): void;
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
declare function createApiClient(config?: Partial<ApiClientConfig> & {
    tenantId?: string;
}): NanoKidsApiClient;
/**
 * Create API client for master console with automatic token refresh.
 * Automatically retrieves and refreshes tokens from localStorage.
 *
 * @param baseURL - Backend API base URL
 * @param onLogout - Callback when user needs to re-authenticate
 */
declare function createMasterApiClient(baseURL?: string, onLogout?: () => void): NanoKidsApiClient;
/**
 * Create API client for tenant app with automatic token refresh.
 * Automatically retrieves and refreshes tokens from localStorage.
 *
 * @param baseURL - Backend API base URL
 * @param tenantId - Tenant identifier for X-Tenant header
 * @param onLogout - Callback when user needs to re-authenticate
 */
declare function createTenantApiClient(baseURL?: string, tenantId?: string, onLogout?: () => void): NanoKidsApiClient;

export { ApiClient, type ApiClientConfig, type BranchDto, BranchService, type BulkAttendanceDto, type BusDto, BusService, type ChangePasswordRequest, type ChangeTenantPasswordRequest, type ClassDto, ClassService, type CreateBranchDto, type CreateBusDto, type CreateClassDto, type CreateDriverDto, type CreateLevelDto, type CreateMasterUserRequest, type CreateParentDto, type CreateRoleDto, type CreateStaffDto, type CreateStudentAttendanceDto, type CreateStudentDailyTrackingDto, type CreateStudentDto, type CreateTenantRequest, type DriverDto, DriverService, type GetBranchesParams, type GetBusesParams, type GetClassesParams, type GetDriversParams, type GetLevelsParams, type GetParentsParams, type GetRolesParams, type GetStaffParams, type GetStudentAttendanceParams, type GetStudentDailyTrackingParams, type GetStudentsParams, type LevelDto, LevelService, type LoginRequest, type LoginResponse, MasterAuthService, type MasterRole, type MasterUserResponse, NanoKidsApiClient, type PagedResult, type ParentDto, ParentService, type RegisterTenantUserRequest, type Result, type RoleDto, RoleService, type StaffDto, StaffService, type StudentAttendanceDto, type StudentAttendanceEntry, StudentAttendanceService, type StudentDailyTrackingDto, StudentDailyTrackingService, type StudentDto, StudentService, TenantAuthService, type TenantListItem, type TenantLoginRequest, type TenantLoginResponse, type TenantResponse, type TenantRole, TenantService, type TenantStatsResponse, TenantStatus, type TenantUserResponse, type TenantUsersPagedResponse, type UpdateBranchDto, type UpdateBusDto, type UpdateClassDto, type UpdateDriverDto, type UpdateLevelDto, type UpdateParentDto, type UpdateRoleDto, type UpdateStaffDto, type UpdateStudentAttendanceDto, type UpdateStudentDailyTrackingDto, type UpdateStudentDto, type UpdateTenantRequest, type UserInfo, createApiClient, createMasterApiClient, createTenantApiClient };
