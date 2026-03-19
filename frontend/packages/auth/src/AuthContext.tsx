'use client';

import React, { createContext, useContext, useState, useEffect, useCallback } from 'react';
import type { 
  AuthContextType, 
  AuthProviderProps, 
  User, 
  AuthTokens, 
  LoginCredentials,
  LoginResponse 
} from './types';
import { getAuthConfig } from './config';

// ========================================
// Create Context
// ========================================

const AuthContext = createContext<AuthContextType | undefined>(undefined);

// ========================================
// Storage Helpers
// ========================================

const isBrowser = typeof window !== 'undefined';

const getStoredItem = (key: string): string | null => {
  if (!isBrowser) return null;
  try {
    return localStorage.getItem(key);
  } catch {
    return null;
  }
};

const setStoredItem = (key: string, value: string): void => {
  if (!isBrowser) return;
  try {
    localStorage.setItem(key, value);
  } catch {
    // Ignore storage errors
  }
};

const removeStoredItem = (key: string): void => {
  if (!isBrowser) return;
  try {
    localStorage.removeItem(key);
  } catch {
    // Ignore storage errors
  }
};

// ========================================
// Auth Provider Component
// ========================================

export function AuthProvider({ 
  children, 
  authType, 
  apiBaseUrl,
  onLoginSuccess,
  onLogout 
}: AuthProviderProps) {
  const config = getAuthConfig(authType);
  
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [tokens, setTokens] = useState<AuthTokens | null>(null);

  // Initialize auth state from storage
  useEffect(() => {
    const initializeAuth = () => {
      const storedUser = getStoredItem(config.userKey);
      const storedToken = getStoredItem(config.tokenKey);
      const storedRefreshToken = getStoredItem(config.refreshTokenKey);

      if (storedUser && storedToken) {
        try {
          const parsedUser = JSON.parse(storedUser) as User;
          setUser(parsedUser);
          setTokens({
            token: storedToken,
            refreshToken: storedRefreshToken || '',
            expiresIn: 3600,
          });
        } catch {
          // Invalid stored data, clear it
          clearStorage();
        }
      }
      setIsLoading(false);
    };

    initializeAuth();
  }, [config.userKey, config.tokenKey, config.refreshTokenKey]);

  // Clear all auth storage
  const clearStorage = useCallback(() => {
    removeStoredItem(config.tokenKey);
    removeStoredItem(config.refreshTokenKey);
    removeStoredItem(config.userKey);
    removeStoredItem(config.tokenExpiryKey);
  }, [config]);

  // Login function
  const login = useCallback(async (email: string, password: string) => {
    setIsLoading(true);
    
    try {
      const endpoint = authType === 'master' 
        ? '/api/auth/login' 
        : '/api/tenant/tenantauth/login';
      
      const headers: Record<string, string> = {
        'Content-Type': 'application/json',
      };

      // Add tenant header for tenant auth
      if (authType === 'tenant') {
        const tenantId = getStoredItem('tenantId');
        if (tenantId) {
          headers['X-Tenant'] = tenantId;
        }
      }

      const response = await fetch(`${apiBaseUrl}${endpoint}`, {
        method: 'POST',
        headers,
        body: JSON.stringify({ email, password } as LoginCredentials),
      });

      if (!response.ok) {
        const error = await response.json();
        throw new Error(error.message || 'Login failed');
      }

      const data: LoginResponse = await response.json();
      
      // Store tokens and user
      setStoredItem(config.tokenKey, data.token);
      setStoredItem(config.refreshTokenKey, data.refreshToken);
      setStoredItem(config.userKey, JSON.stringify(data.user));
      
      // Calculate and store expiry
      const expiryTime = Date.now() + (data.expiresIn * 1000);
      setStoredItem(config.tokenExpiryKey, expiryTime.toString());

      setUser(data.user);
      setTokens({
        token: data.token,
        refreshToken: data.refreshToken,
        expiresIn: data.expiresIn,
      });

      onLoginSuccess?.(data.user, {
        token: data.token,
        refreshToken: data.refreshToken,
        expiresIn: data.expiresIn,
      });
    } catch (error) {
      throw error;
    } finally {
      setIsLoading(false);
    }
  }, [apiBaseUrl, authType, config, onLoginSuccess]);

  // Logout function
  const logout = useCallback(() => {
    clearStorage();
    setUser(null);
    setTokens(null);
    onLogout?.();
  }, [clearStorage, onLogout]);

  // Refresh token function
  const refreshToken = useCallback(async (): Promise<boolean> => {
    const currentRefreshToken = getStoredItem(config.refreshTokenKey);
    
    if (!currentRefreshToken) {
      logout();
      return false;
    }

    try {
      const endpoint = authType === 'master'
        ? '/api/auth/refresh'
        : '/api/tenant/tenantauth/refresh';

      const response = await fetch(`${apiBaseUrl}${endpoint}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ refreshToken: currentRefreshToken }),
      });

      if (!response.ok) {
        logout();
        return false;
      }

      const data = await response.json();
      
      setStoredItem(config.tokenKey, data.token);
      setStoredItem(config.refreshTokenKey, data.refreshToken);
      
      const expiryTime = Date.now() + (data.expiresIn * 1000);
      setStoredItem(config.tokenExpiryKey, expiryTime.toString());

      setTokens({
        token: data.token,
        refreshToken: data.refreshToken,
        expiresIn: data.expiresIn,
      });

      return true;
    } catch {
      logout();
      return false;
    }
  }, [apiBaseUrl, authType, config, logout]);

  // Check if user has a specific role
  const hasRole = useCallback((role: string): boolean => {
    return user?.roles.includes(role) ?? false;
  }, [user]);

  // Check if user has any of the specified roles
  const hasAnyRole = useCallback((roles: string[]): boolean => {
    return user?.roles.some(r => roles.includes(r)) ?? false;
  }, [user]);

  const value: AuthContextType = {
    user,
    isAuthenticated: !!user && !!tokens,
    isLoading,
    login,
    logout,
    refreshToken,
    hasRole,
    hasAnyRole,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}

// ========================================
// Custom Hook
// ========================================

export function useAuth(): AuthContextType {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}

// ========================================
// Utility Hooks
// ========================================

export function useAuthToken(): string | null {
  const { user } = useAuth();
  const [token, setToken] = useState<string | null>(null);
  
  useEffect(() => {
    // Get token from localStorage based on auth type
    const masterToken = getStoredItem('token');
    const tenantToken = getStoredItem('tenant_token');
    setToken(user?.tenantId ? tenantToken : masterToken);
  }, [user]);
  
  return token;
}

export function useIsAuthenticated(): boolean {
  const { isAuthenticated, isLoading } = useAuth();
  return isAuthenticated && !isLoading;
}
