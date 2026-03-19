// ========================================
// Auth Package - Main Exports
// ========================================

// Context
export { AuthProvider, useAuth, useAuthToken, useIsAuthenticated } from './AuthContext';

// Protected Route
export { ProtectedRoute, PublicOnlyRoute, RoleBased } from './ProtectedRoute';

// Config
export { MASTER_AUTH_CONFIG, TENANT_AUTH_CONFIG, getAuthConfig } from './config';

// Types
export type {
  User,
  AuthTokens,
  AuthContextType,
  AuthProviderProps,
  LoginCredentials,
  LoginResponse,
  AuthConfig,
} from './types';
