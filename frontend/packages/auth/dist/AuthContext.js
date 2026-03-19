'use client';
import { jsx as _jsx } from "react/jsx-runtime";
import { createContext, useContext, useState, useEffect, useCallback } from 'react';
import { getAuthConfig } from './config';
const AuthContext = createContext(undefined);
const isBrowser = typeof window !== 'undefined';
const getStoredItem = (key) => {
    if (!isBrowser)
        return null;
    try {
        return localStorage.getItem(key);
    }
    catch {
        return null;
    }
};
const setStoredItem = (key, value) => {
    if (!isBrowser)
        return;
    try {
        localStorage.setItem(key, value);
    }
    catch {
    }
};
const removeStoredItem = (key) => {
    if (!isBrowser)
        return;
    try {
        localStorage.removeItem(key);
    }
    catch {
    }
};
export function AuthProvider({ children, authType, apiBaseUrl, onLoginSuccess, onLogout }) {
    const config = getAuthConfig(authType);
    const [user, setUser] = useState(null);
    const [isLoading, setIsLoading] = useState(true);
    const [tokens, setTokens] = useState(null);
    useEffect(() => {
        const initializeAuth = () => {
            const storedUser = getStoredItem(config.userKey);
            const storedToken = getStoredItem(config.tokenKey);
            const storedRefreshToken = getStoredItem(config.refreshTokenKey);
            if (storedUser && storedToken) {
                try {
                    const parsedUser = JSON.parse(storedUser);
                    setUser(parsedUser);
                    setTokens({
                        token: storedToken,
                        refreshToken: storedRefreshToken || '',
                        expiresIn: 3600,
                    });
                }
                catch {
                    clearStorage();
                }
            }
            setIsLoading(false);
        };
        initializeAuth();
    }, [config.userKey, config.tokenKey, config.refreshTokenKey]);
    const clearStorage = useCallback(() => {
        removeStoredItem(config.tokenKey);
        removeStoredItem(config.refreshTokenKey);
        removeStoredItem(config.userKey);
        removeStoredItem(config.tokenExpiryKey);
    }, [config]);
    const login = useCallback(async (email, password) => {
        setIsLoading(true);
        try {
            const endpoint = authType === 'master'
                ? '/api/auth/login'
                : '/api/tenant/tenantauth/login';
            const headers = {
                'Content-Type': 'application/json',
            };
            if (authType === 'tenant') {
                const tenantId = getStoredItem('tenantId');
                if (tenantId) {
                    headers['X-Tenant'] = tenantId;
                }
            }
            const response = await fetch(`${apiBaseUrl}${endpoint}`, {
                method: 'POST',
                headers,
                body: JSON.stringify({ email, password }),
            });
            if (!response.ok) {
                const error = await response.json();
                throw new Error(error.message || 'Login failed');
            }
            const data = await response.json();
            setStoredItem(config.tokenKey, data.token);
            setStoredItem(config.refreshTokenKey, data.refreshToken);
            setStoredItem(config.userKey, JSON.stringify(data.user));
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
        }
        catch (error) {
            throw error;
        }
        finally {
            setIsLoading(false);
        }
    }, [apiBaseUrl, authType, config, onLoginSuccess]);
    const logout = useCallback(() => {
        clearStorage();
        setUser(null);
        setTokens(null);
        onLogout?.();
    }, [clearStorage, onLogout]);
    const refreshToken = useCallback(async () => {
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
        }
        catch {
            logout();
            return false;
        }
    }, [apiBaseUrl, authType, config, logout]);
    const hasRole = useCallback((role) => {
        return user?.roles.includes(role) ?? false;
    }, [user]);
    const hasAnyRole = useCallback((roles) => {
        return user?.roles.some(r => roles.includes(r)) ?? false;
    }, [user]);
    const value = {
        user,
        isAuthenticated: !!user && !!tokens,
        isLoading,
        login,
        logout,
        refreshToken,
        hasRole,
        hasAnyRole,
    };
    return (_jsx(AuthContext.Provider, { value: value, children: children }));
}
export function useAuth() {
    const context = useContext(AuthContext);
    if (context === undefined) {
        throw new Error('useAuth must be used within an AuthProvider');
    }
    return context;
}
export function useAuthToken() {
    const { user } = useAuth();
    const [token, setToken] = useState(null);
    useEffect(() => {
        const masterToken = getStoredItem('token');
        const tenantToken = getStoredItem('tenant_token');
        setToken(user?.tenantId ? tenantToken : masterToken);
    }, [user]);
    return token;
}
export function useIsAuthenticated() {
    const { isAuthenticated, isLoading } = useAuth();
    return isAuthenticated && !isLoading;
}
