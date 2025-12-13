'use strict';

var axios = require('axios');

function _interopDefault (e) { return e && e.__esModule ? e : { default: e }; }

var axios__default = /*#__PURE__*/_interopDefault(axios);

// src/types.ts
var TenantStatus = /* @__PURE__ */ ((TenantStatus2) => {
  TenantStatus2[TenantStatus2["Active"] = 0] = "Active";
  TenantStatus2[TenantStatus2["Suspended"] = 1] = "Suspended";
  TenantStatus2[TenantStatus2["Cancelled"] = 2] = "Cancelled";
  return TenantStatus2;
})(TenantStatus || {});
var ApiClient = class {
  constructor(config) {
    this.isRefreshing = false;
    this.refreshPromise = null;
    this.config = config;
    this.client = axios__default.default.create({
      baseURL: config.baseURL,
      headers: {
        "Content-Type": "application/json"
      },
      timeout: 3e4
    });
    this.setupInterceptors();
  }
  setupInterceptors() {
    this.client.interceptors.request.use(
      (config) => {
        const token = this.config.getToken?.();
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
        }
        const tenantId = this.config.getTenantId?.();
        if (tenantId) {
          config.headers["X-Tenant"] = tenantId;
        }
        const branchIds = this.config.getBranchIds?.();
        console.log("[API Client] getBranchIds result:", branchIds);
        console.log("[API Client] Request URL:", config.url);
        if (branchIds) {
          config.headers["X-Branch"] = branchIds;
          console.log("[API Client] Added X-Branch header:", branchIds);
        } else {
          console.log("[API Client] No X-Branch header (All branches mode)");
        }
        return config;
      },
      (error) => Promise.reject(error)
    );
    this.client.interceptors.response.use(
      (response) => response,
      async (error) => {
        const originalRequest = error.config;
        if (error.response?.status === 401 && !originalRequest._retry) {
          const isAuthEndpoint = originalRequest.url?.includes("/auth/login") || originalRequest.url?.includes("/auth/refresh");
          if (!isAuthEndpoint && this.config.getRefreshToken && this.config.setTokens) {
            originalRequest._retry = true;
            try {
              const newToken = await this.refreshAccessToken();
              if (newToken && originalRequest.headers) {
                originalRequest.headers.Authorization = `Bearer ${newToken}`;
                return this.client(originalRequest);
              }
            } catch (refreshError) {
              this.config.onUnauthorized?.();
              return Promise.reject(refreshError);
            }
          }
        }
        if (error.response?.status === 401) {
          this.config.onUnauthorized?.();
        }
        if (error.response?.data) {
          return Promise.reject(error.response.data);
        }
        const fallbackError = {
          success: false,
          error: error.message || "An unexpected error occurred"
        };
        return Promise.reject(fallbackError);
      }
    );
  }
  async refreshAccessToken() {
    if (this.isRefreshing && this.refreshPromise) {
      return this.refreshPromise;
    }
    this.isRefreshing = true;
    this.refreshPromise = (async () => {
      try {
        const token = this.config.getToken?.();
        const refreshToken = this.config.getRefreshToken?.();
        if (!token || !refreshToken) {
          throw new Error("No tokens available");
        }
        const refreshEndpoint = this.config.authType === "tenant" ? "/api/tenant/tenantauth/refresh" : "/api/master/auth/refresh";
        const response = await axios__default.default.post(
          `${this.config.baseURL}${refreshEndpoint}`,
          { token, refreshToken },
          {
            headers: {
              "Content-Type": "application/json",
              ...this.config.getTenantId?.() && { "X-Tenant": this.config.getTenantId() }
            }
          }
        );
        if (response.data.success && response.data.data) {
          const { token: newToken, refreshToken: newRefreshToken } = response.data.data;
          this.config.setTokens?.(newToken, newRefreshToken);
          return newToken;
        }
        return null;
      } catch (error) {
        console.error("Token refresh failed:", error);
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
  setBaseURL(baseURL) {
    this.client.defaults.baseURL = baseURL;
  }
  /**
   * Update token getter function
   */
  setTokenGetter(getToken) {
    this.config.getToken = getToken;
  }
  /**
   * Update tenant ID getter function
   */
  setTenantIdGetter(getTenantId) {
    this.config.getTenantId = getTenantId;
  }
};

// src/masterAuth.ts
var MasterAuthService = class extends ApiClient {
  /**
   * Login as master user (SuperAdmin/CustomerServices).
   */
  async login(request) {
    const { data } = await this.client.post(
      "/api/master/auth/login",
      request
    );
    return data;
  }
  /**
   * Refresh access token using refresh token.
   */
  async refreshToken(token, refreshToken) {
    const { data } = await this.client.post(
      "/api/master/auth/refresh",
      { token, refreshToken }
    );
    return data;
  }
  /**
   * Get current authenticated master user info.
   */
  async getCurrentUser() {
    const { data } = await this.client.get("/api/master/auth/me");
    return data;
  }
  /**
   * Change current user's password.
   */
  async changePassword(request) {
    const { data } = await this.client.post(
      "/api/master/auth/change-password",
      request
    );
    return data;
  }
  /**
   * Get all master users (SuperAdmin only).
   */
  async getAllUsers() {
    const { data } = await this.client.get(
      "/api/master/auth/users"
    );
    return data;
  }
  /**
   * Create a new master user (SuperAdmin only).
   */
  async createUser(request) {
    const { data } = await this.client.post(
      "/api/master/auth/users",
      request
    );
    return data;
  }
  /**
   * Activate a master user (SuperAdmin only).
   */
  async activateUser(userId) {
    const { data } = await this.client.post(
      `/api/master/auth/users/${userId}/activate`
    );
    return data;
  }
  /**
   * Deactivate a master user (SuperAdmin only).
   */
  async deactivateUser(userId) {
    const { data } = await this.client.post(
      `/api/master/auth/users/${userId}/deactivate`
    );
    return data;
  }
};

// src/tenants.ts
var TenantService = class extends ApiClient {
  /**
   * Get all tenants.
   */
  async getAllTenants() {
    const { data } = await this.client.get("/api/tenants");
    return data;
  }
  /**
   * Get tenant by ID.
   */
  async getTenantById(id) {
    const { data } = await this.client.get(`/api/tenants/${id}`);
    return data;
  }
  /**
   * Get tenant by identifier (subdomain).
   */
  async getTenantByIdentifier(identifier) {
    const { data } = await this.client.get(
      `/api/tenants/by-identifier/${identifier}`
    );
    return data;
  }
  /**
   * Get tenant statistics for dashboard.
   */
  async getTenantStats() {
    const { data } = await this.client.get("/api/tenants/stats");
    return data;
  }
  /**
   * Create a new tenant with database provisioning.
   */
  async createTenant(request) {
    const { data } = await this.client.post("/api/tenants", request);
    return data;
  }
  /**
   * Update tenant details.
   */
  async updateTenant(id, request) {
    const { data } = await this.client.put(
      `/api/tenants/${id}`,
      request
    );
    return data;
  }
  /**
   * Activate a tenant.
   */
  async activateTenant(id) {
    const { data } = await this.client.post(`/api/tenants/${id}/activate`);
    return data;
  }
  /**
   * Suspend a tenant.
   */
  async suspendTenant(id) {
    const { data } = await this.client.post(`/api/tenants/${id}/suspend`);
    return data;
  }
  /**
   * Cancel tenant subscription (data retained for grace period).
   */
  async cancelTenant(id) {
    const { data } = await this.client.post(`/api/tenants/${id}/cancel`);
    return data;
  }
  /**
   * Permanently delete tenant and database.
   * CAUTION: This action is irreversible!
   */
  async deleteTenant(id) {
    const { data } = await this.client.delete(`/api/tenants/${id}`, {
      params: { confirmDelete: true }
    });
    return data;
  }
  /**
   * Manually provision tenant database.
   */
  async provisionTenantDatabase(id) {
    const { data } = await this.client.post(`/api/tenants/${id}/provision`);
    return data;
  }
};

// src/tenantAuth.ts
var TenantAuthService = class extends ApiClient {
  /**
   * Login as a tenant user.
   * Requires X-Tenant header.
   */
  async login(request) {
    const { data } = await this.client.post(
      "/api/tenant/tenantauth/login",
      request
    );
    return data;
  }
  /**
   * Refresh access token using refresh token.
   * Requires X-Tenant header.
   */
  async refreshToken(token, refreshToken) {
    const { data } = await this.client.post(
      "/api/tenant/tenantauth/refresh",
      { token, refreshToken }
    );
    return data;
  }
  /**
   * Get current authenticated tenant user info.
   */
  async getCurrentUser() {
    const { data } = await this.client.get(
      "/api/tenant/tenantauth/me"
    );
    return data;
  }
  /**
   * Get all tenant users (paginated).
   * Requires TenantAdmin role.
   */
  async getUsers(page = 1, pageSize = 20) {
    const { data } = await this.client.get(
      "/api/tenant/tenantauth/users",
      {
        params: { page, pageSize }
      }
    );
    return data;
  }
  /**
   * Register a new tenant user.
   * Requires TenantAdmin role.
   */
  async registerUser(request) {
    const { data } = await this.client.post(
      "/api/tenant/tenantauth/users",
      request
    );
    return data;
  }
  /**
   * Change user password.
   * Users can change their own password, or TenantAdmin can change any password.
   */
  async changePassword(userId, request) {
    const { data } = await this.client.post(
      `/api/tenant/tenantauth/users/${userId}/change-password`,
      request
    );
    return data;
  }
  /**
   * Activate a tenant user.
   * Requires TenantAdmin role.
   */
  async activateUser(userId) {
    const { data } = await this.client.post(
      `/api/tenant/tenantauth/users/${userId}/activate`
    );
    return data;
  }
  /**
   * Deactivate a tenant user.
   * Requires TenantAdmin role.
   */
  async deactivateUser(userId) {
    const { data } = await this.client.post(
      `/api/tenant/tenantauth/users/${userId}/deactivate`
    );
    return data;
  }
};

// src/classes.ts
var ClassService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  /**
   * Get paginated list of classes with optional filters.
   */
  async getClasses(params) {
    const queryParams = new URLSearchParams();
    if (params?.pageNumber) queryParams.append("pageNumber", params.pageNumber.toString());
    if (params?.pageSize) queryParams.append("pageSize", params.pageSize.toString());
    if (params?.branchId) queryParams.append("branchId", params.branchId);
    if (params?.teacherId) queryParams.append("teacherId", params.teacherId);
    if (params?.isActive !== void 0) queryParams.append("isActive", params.isActive.toString());
    if (params?.searchTerm) queryParams.append("searchTerm", params.searchTerm);
    const query = queryParams.toString();
    const url = query ? `/api/classes?${query}` : "/api/classes";
    const { data } = await this.client.get(url);
    return data;
  }
  /**
   * Get a specific class by ID.
   */
  async getClassById(id) {
    const { data } = await this.client.get(`/api/classes/${id}`);
    return data;
  }
  /**
   * Create a new class.
   */
  async createClass(data) {
    const { data: result } = await this.client.post("/api/classes", data);
    return result;
  }
  /**
   * Update an existing class.
   */
  async updateClass(id, data) {
    const { data: result } = await this.client.put(`/api/classes/${id}`, data);
    return result;
  }
  /**
   * Delete a class (soft delete).
   */
  async deleteClass(id) {
    const { data } = await this.client.delete(`/api/classes/${id}`);
    return data;
  }
};

// src/branches.ts
var BranchService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  /**
   * Get paginated list of branches with filters
   */
  async getBranches(params) {
    const { data } = await this.client.get("/api/branches", { params });
    return data;
  }
  /**
   * Get branches accessible to the current user
   * Returns all active branches for Tenant Admin, or user's assigned branch for others
   */
  async getMyBranches() {
    const { data } = await this.client.get("/api/branches/my-branches");
    return data;
  }
  /**
   * Get branch by ID
   */
  async getBranchById(id) {
    const { data } = await this.client.get(`/api/branches/${id}`);
    return data;
  }
  /**
   * Create a new branch
   */
  async createBranch(dto) {
    const { data } = await this.client.post("/api/branches", dto);
    return data;
  }
  /**
   * Update an existing branch
   */
  async updateBranch(id, dto) {
    const { data } = await this.client.put(`/api/branches/${id}`, dto);
    return data;
  }
  /**
   * Delete a branch
   */
  async deleteBranch(id) {
    const { data } = await this.client.delete(`/api/branches/${id}`);
    return data;
  }
};

// src/buses.ts
var BusService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  /**
   * Get paginated list of buses with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getBuses(params) {
    const queryParams = new URLSearchParams();
    if (params?.pageNumber) queryParams.append("pageNumber", params.pageNumber.toString());
    if (params?.pageSize) queryParams.append("pageSize", params.pageSize.toString());
    if (params?.branchId) queryParams.append("branchId", params.branchId);
    if (params?.searchTerm) queryParams.append("searchTerm", params.searchTerm);
    const query = queryParams.toString();
    const url = query ? `/api/buses?${query}` : "/api/buses";
    const { data } = await this.client.get(url);
    return data;
  }
  /**
   * Get a specific bus by ID.
   * @param id Bus ID (Guid)
   * @returns Single bus wrapped in Result<T>
   */
  async getBusById(id) {
    const { data } = await this.client.get(`/api/buses/${id}`);
    return data;
  }
  /**
   * Create a new bus.
   * @param dto Create data transfer object
   * @returns Created bus wrapped in Result<T>
   */
  async createBus(dto) {
    const { data } = await this.client.post("/api/buses", dto);
    return data;
  }
  /**
   * Update an existing bus.
   * @param id Bus ID to update
   * @param dto Update data transfer object
   * @returns Updated bus wrapped in Result<T>
   */
  async updateBus(id, dto) {
    const { data } = await this.client.put(`/api/buses/${id}`, dto);
    return data;
  }
  /**
   * Delete a bus (soft delete).
   * @param id Bus ID to delete
   * @returns Success result
   */
  async deleteBus(id) {
    const { data } = await this.client.delete(`/api/buses/${id}`);
    return data;
  }
};

// src/drivers.ts
var DriverService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  /**
   * Get paginated list of drivers with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getDrivers(params) {
    const queryParams = new URLSearchParams();
    if (params?.pageNumber) queryParams.append("pageNumber", params.pageNumber.toString());
    if (params?.pageSize) queryParams.append("pageSize", params.pageSize.toString());
    if (params?.branchId) queryParams.append("branchId", params.branchId);
    if (params?.searchTerm) queryParams.append("searchTerm", params.searchTerm);
    const query = queryParams.toString();
    const url = query ? `/api/drivers?${query}` : "/api/drivers";
    const { data } = await this.client.get(url);
    return data;
  }
  /**
   * Get a specific driver by ID.
   * @param id Driver ID (Guid)
   * @returns Single driver wrapped in Result<T>
   */
  async getDriverById(id) {
    const { data } = await this.client.get(`/api/drivers/${id}`);
    return data;
  }
  /**
   * Create a new driver.
   * @param dto Create data transfer object
   * @returns Created driver wrapped in Result<T>
   */
  async createDriver(dto) {
    const { data } = await this.client.post("/api/drivers", dto);
    return data;
  }
  /**
   * Update an existing driver.
   * @param id Driver ID to update
   * @param dto Update data transfer object
   * @returns Updated driver wrapped in Result<T>
   */
  async updateDriver(id, dto) {
    const { data } = await this.client.put(`/api/drivers/${id}`, dto);
    return data;
  }
  /**
   * Delete a driver (soft delete).
   * @param id Driver ID to delete
   * @returns Success result
   */
  async deleteDriver(id) {
    const { data } = await this.client.delete(`/api/drivers/${id}`);
    return data;
  }
};

// src/levels.ts
var LevelService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  async getLevels(params = {}) {
    const { data } = await this.client.get("/api/levels", { params });
    return data;
  }
  async getLevelById(id) {
    const { data } = await this.client.get(`/api/levels/${id}`);
    return data;
  }
  async createLevel(dto) {
    const { data } = await this.client.post("/api/levels", dto);
    return data;
  }
  async updateLevel(id, dto) {
    const { data } = await this.client.put(`/api/levels/${id}`, dto);
    return data;
  }
  async deleteLevel(id) {
    const { data } = await this.client.delete(`/api/levels/${id}`);
    return data;
  }
};

// src/parents.ts
var ParentService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  async getParents(params) {
    const { data } = await this.client.get("/api/parents", { params });
    return data;
  }
  async getParentById(id) {
    const { data } = await this.client.get(`/api/parents/${id}`);
    return data;
  }
  async createParent(dto) {
    const { data } = await this.client.post("/api/parents", dto);
    return data;
  }
  async updateParent(id, dto) {
    const { data } = await this.client.put(`/api/parents/${id}`, dto);
    return data;
  }
  async deleteParent(id) {
    const { data } = await this.client.delete(`/api/parents/${id}`);
    return data;
  }
};

// src/students.ts
var StudentService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  async getStudents(params) {
    const { data } = await this.client.get("/api/students", { params });
    return data;
  }
  async getStudentById(id) {
    const { data } = await this.client.get(`/api/students/${id}`);
    return data;
  }
  async createStudent(dto) {
    const { data } = await this.client.post("/api/students", dto);
    return data;
  }
  async updateStudent(id, dto) {
    const { data } = await this.client.put(`/api/students/${id}`, dto);
    return data;
  }
  async deleteStudent(id) {
    const { data } = await this.client.delete(`/api/students/${id}`);
    return data;
  }
};

// src/roles.ts
var RoleService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  // ========================================
  // READ Operations
  // ========================================
  /**
   * Get paginated list of roles with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getRoles(params) {
    const queryParams = new URLSearchParams();
    if (params?.pageNumber) queryParams.append("pageNumber", params.pageNumber.toString());
    if (params?.pageSize) queryParams.append("pageSize", params.pageSize.toString());
    if (params?.branchId) queryParams.append("branchId", params.branchId);
    if (params?.searchTerm) queryParams.append("searchTerm", params.searchTerm);
    const query = queryParams.toString();
    const url = query ? `/api/roles?${query}` : "/api/roles";
    const { data } = await this.client.get(url);
    return data;
  }
  /**
   * Get a specific role by ID.
   * @param id Role ID (Guid)
   * @returns Single role wrapped in Result<T>
   */
  async getRoleById(id) {
    const { data } = await this.client.get(`/api/roles/${id}`);
    return data;
  }
  // ========================================
  // CREATE Operation
  // ========================================
  /**
   * Create a new role.
   * @param dto Create data transfer object
   * @returns Created role wrapped in Result<T>
   */
  async createRole(dto) {
    const { data } = await this.client.post("/api/roles", dto);
    return data;
  }
  // ========================================
  // UPDATE Operation
  // ========================================
  /**
   * Update an existing role.
   * @param id Role ID to update
   * @param dto Update data transfer object
   * @returns Updated role wrapped in Result<T>
   */
  async updateRole(id, dto) {
    const { data } = await this.client.put(`/api/roles/${id}`, dto);
    return data;
  }
  // ========================================
  // DELETE Operation
  // ========================================
  /**
   * Delete a role (soft delete).
   * @param id Role ID to delete
   * @returns Success result
   */
  async deleteRole(id) {
    const { data } = await this.client.delete(`/api/roles/${id}`);
    return data;
  }
};

// src/staff.ts
var StaffService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  // ========================================
  // READ Operations
  // ========================================
  /**
   * Get paginated list of staff with optional filters.
   * @param params Query parameters for filtering and pagination
   * @returns Paginated result wrapped in Result<T>
   */
  async getStaff(params) {
    const queryParams = new URLSearchParams();
    if (params?.pageNumber) queryParams.append("pageNumber", params.pageNumber.toString());
    if (params?.pageSize) queryParams.append("pageSize", params.pageSize.toString());
    if (params?.branchId) queryParams.append("branchId", params.branchId);
    if (params?.roleID) queryParams.append("roleID", params.roleID);
    if (params?.isActive !== void 0) queryParams.append("isActive", params.isActive.toString());
    if (params?.searchTerm) queryParams.append("searchTerm", params.searchTerm);
    const query = queryParams.toString();
    const url = query ? `/api/staff?${query}` : "/api/staff";
    const { data } = await this.client.get(url);
    return data;
  }
  /**
   * Get a specific staff member by ID.
   * @param id Staff ID (Guid)
   * @returns Single staff member wrapped in Result<T>
   */
  async getStaffById(id) {
    const { data } = await this.client.get(`/api/staff/${id}`);
    return data;
  }
  // ========================================
  // CREATE Operation
  // ========================================
  /**
   * Create a new staff member.
   * @param dto Create data transfer object
   * @returns Created staff member wrapped in Result<T>
   */
  async createStaff(dto) {
    const { data } = await this.client.post("/api/staff", dto);
    return data;
  }
  // ========================================
  // UPDATE Operation
  // ========================================
  /**
   * Update an existing staff member.
   * @param id Staff ID to update
   * @param dto Update data transfer object
   * @returns Updated staff member wrapped in Result<T>
   */
  async updateStaff(id, dto) {
    const { data } = await this.client.put(`/api/staff/${id}`, dto);
    return data;
  }
  // ========================================
  // DELETE Operation
  // ========================================
  /**
   * Delete a staff member (soft delete).
   * @param id Staff ID to delete
   * @returns Success result
   */
  async deleteStaff(id) {
    const { data } = await this.client.delete(`/api/staff/${id}`);
    return data;
  }
};

// src/student-daily-tracking.ts
var StudentDailyTrackingService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  async getStudentDailyTrackings(params) {
    const { data } = await this.client.get(
      "/api/student-daily-tracking",
      { params }
    );
    return data;
  }
  async getStudentDailyTrackingById(id) {
    const { data } = await this.client.get(
      `/api/student-daily-tracking/${id}`
    );
    return data;
  }
  async createStudentDailyTracking(dto) {
    const { data } = await this.client.post(
      "/api/student-daily-tracking",
      dto
    );
    return data;
  }
  async updateStudentDailyTracking(id, dto) {
    const { data } = await this.client.put(
      `/api/student-daily-tracking/${id}`,
      dto
    );
    return data;
  }
  async deleteStudentDailyTracking(id) {
    const { data } = await this.client.delete(
      `/api/student-daily-tracking/${id}`
    );
    return data;
  }
};

// src/student-attendance.ts
var StudentAttendanceService = class extends ApiClient {
  constructor(config) {
    super(config);
  }
  async getStudentAttendances(params) {
    const { data } = await this.client.get("/api/StudentAttendance", { params });
    return data;
  }
  async getStudentAttendanceById(id) {
    const { data } = await this.client.get(`/api/StudentAttendance/${id}`);
    return data;
  }
  async createStudentAttendance(dto) {
    const { data } = await this.client.post("/api/StudentAttendance", dto);
    return data;
  }
  async updateStudentAttendance(id, dto) {
    const { data } = await this.client.put(`/api/StudentAttendance/${id}`, dto);
    return data;
  }
  async deleteStudentAttendance(id) {
    const { data } = await this.client.delete(`/api/StudentAttendance/${id}`);
    return data;
  }
  async bulkCreateAttendance(dto) {
    const { data } = await this.client.post("/api/StudentAttendance/bulk", dto);
    return data;
  }
};

// src/index.ts
var isBrowser = (() => {
  try {
    return typeof localStorage !== "undefined";
  } catch {
    return false;
  }
})();
var NanoKidsApiClient = class {
  constructor(config) {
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
  setBaseURL(baseURL) {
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
  setTokenGetter(getToken) {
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
  setTenantIdGetter(getTenantId) {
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
};
function createApiClient(config) {
  const defaultConfig = {
    baseURL: config?.baseURL || process.env.NEXT_PUBLIC_API_URL || "http://localhost:5072",
    getToken: config?.getToken,
    getRefreshToken: config?.getRefreshToken,
    setTokens: config?.setTokens,
    getTenantId: config?.getTenantId || (config?.tenantId ? () => config.tenantId || null : void 0),
    getBranchIds: config?.getBranchIds,
    onUnauthorized: config?.onUnauthorized,
    authType: config?.authType
  };
  return new NanoKidsApiClient(defaultConfig);
}
function createMasterApiClient(baseURL, onLogout) {
  return createApiClient({
    baseURL: baseURL || process.env.NEXT_PUBLIC_API_URL,
    authType: "master",
    getToken: () => {
      if (isBrowser) {
        return localStorage.getItem("token");
      }
      return null;
    },
    getRefreshToken: () => {
      if (isBrowser) {
        return localStorage.getItem("refreshToken");
      }
      return null;
    },
    setTokens: (token, refreshToken) => {
      if (isBrowser) {
        localStorage.setItem("token", token);
        localStorage.setItem("refreshToken", refreshToken);
      }
    },
    onUnauthorized: () => {
      if (isBrowser) {
        localStorage.removeItem("token");
        localStorage.removeItem("refreshToken");
        localStorage.removeItem("user");
      }
      onLogout?.();
    }
  });
}
function createTenantApiClient(baseURL, tenantId, onLogout) {
  return createApiClient({
    baseURL: baseURL || process.env.NEXT_PUBLIC_API_URL,
    authType: "tenant",
    tenantId: tenantId || (isBrowser ? localStorage.getItem("tenantId") : null) || void 0,
    getToken: () => {
      if (isBrowser) {
        return localStorage.getItem("tenant_token");
      }
      return null;
    },
    getRefreshToken: () => {
      if (isBrowser) {
        return localStorage.getItem("tenant_refreshToken");
      }
      return null;
    },
    setTokens: (token, refreshToken) => {
      if (isBrowser) {
        localStorage.setItem("tenant_token", token);
        localStorage.setItem("tenant_refreshToken", refreshToken);
      }
    },
    onUnauthorized: () => {
      if (isBrowser) {
        localStorage.removeItem("tenant_token");
        localStorage.removeItem("tenant_refreshToken");
        localStorage.removeItem("tenant_user");
        localStorage.removeItem("tenantId");
      }
      onLogout?.();
    }
  });
}

exports.ApiClient = ApiClient;
exports.BranchService = BranchService;
exports.BusService = BusService;
exports.ClassService = ClassService;
exports.DriverService = DriverService;
exports.LevelService = LevelService;
exports.MasterAuthService = MasterAuthService;
exports.NanoKidsApiClient = NanoKidsApiClient;
exports.ParentService = ParentService;
exports.RoleService = RoleService;
exports.StaffService = StaffService;
exports.StudentAttendanceService = StudentAttendanceService;
exports.StudentDailyTrackingService = StudentDailyTrackingService;
exports.StudentService = StudentService;
exports.TenantAuthService = TenantAuthService;
exports.TenantService = TenantService;
exports.TenantStatus = TenantStatus;
exports.createApiClient = createApiClient;
exports.createMasterApiClient = createMasterApiClient;
exports.createTenantApiClient = createTenantApiClient;
//# sourceMappingURL=index.js.map
//# sourceMappingURL=index.js.map