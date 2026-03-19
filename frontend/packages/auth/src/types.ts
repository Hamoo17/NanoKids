// ========================================
// Auth Types
// ========================================

export interface User {
  id: string;
  email: string;
  fullName: string;
  roles: string[];
  tenantId?: string;
  tenantName?: string;
  branchId?: string;
}

export interface AuthTokens {
  token: string;
  refreshToken: string;
  expiresIn: number;
}

export interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (email: string, password: string) => Promise<void>;
  logout: () => void;
  refreshToken: () => Promise<boolean>;
  hasRole: (role: string) => boolean;
  hasAnyRole: (roles: string[]) => boolean;
}

export interface AuthProviderProps {
  children: React.ReactNode;
  authType: 'master' | 'tenant';
  apiBaseUrl: string;
  onLoginSuccess?: (user: User, tokens: AuthTokens) => void;
  onLogout?: () => void;
}

export interface LoginCredentials {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  expiresIn: number;
  user: User;
}

export interface AuthConfig {
  tokenKey: string;
  refreshTokenKey: string;
  userKey: string;
  tokenExpiryKey: string;
}
